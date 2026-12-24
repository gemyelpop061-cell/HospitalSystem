using System.Globalization;
using HospitalSystem.DataAccess;
using HospitalSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalSystem.Controllers;

public class DoctorController : Controller
{
    private readonly ApplicationDbContext _db;
    public DoctorController(ApplicationDbContext db) => _db = db;

    // 9:00 AM to 4:30 PM, every 30 minutes (16 slots)
    private static readonly TimeOnly[] Slots =
        Enumerable.Range(0, 16).Select(i => new TimeOnly(9, 0).AddMinutes(30 * i)).ToArray();

    public async Task<IActionResult> Index(FilterDoctor filter, int pageNumber = 1)
    {
        var query = _db.Doctors.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filter.Name))
            query = query.Where(d => d.Name.Contains(filter.Name.Trim()));
        if (!string.IsNullOrWhiteSpace(filter.Specialization))
            query = query.Where(d => d.Specialization.Contains(filter.Specialization.Trim()));

        var totalPages = Math.Max(1, (int)Math.Ceiling(await query.CountAsync() / 3.0));
        pageNumber = Math.Clamp(pageNumber, 1, totalPages);
        ViewBag.Filter = filter;
        ViewBag.Page = pageNumber;
        ViewBag.TotalPages = totalPages;

        return View(await query.OrderBy(d => d.Id).Skip((pageNumber - 1) * 3).Take(3).ToListAsync());
    }

    public async Task<IActionResult> Appointments() =>
        View(await _db.Appointments.AsNoTracking().Include(a => a.Doctor)
                      .OrderBy(a => a.Date).ThenBy(a => a.Time).ToListAsync());

    [HttpGet]
    public async Task<IActionResult> Create(int doctorId)
    {
        var doctor = await _db.Doctors.FindAsync(doctorId);
        if (doctor == null) return NotFound();

        FillSlots();
        return View(new BookViewModel { DoctorId = doctorId, Doctor = doctor });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookViewModel model)
    {
        model.Doctor = await _db.Doctors.FindAsync(model.DoctorId);
        if (model.Doctor == null) return NotFound();

        var validTime = TimeOnly.TryParseExact(model.Time, "HH:mm",
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out var time)
                        && Slots.Contains(time);
        if (!validTime)
            ModelState.AddModelError(nameof(model.Time), "Choose one of the listed times.");

        if (model.Date is DateOnly date)
        {
            if (date.DayOfWeek is DayOfWeek.Friday or DayOfWeek.Saturday)
                ModelState.AddModelError(nameof(model.Date), "Appointments are Sunday to Thursday only.");
            else if (validTime && date.ToDateTime(time) <= DateTime.Now)
                ModelState.AddModelError(nameof(model.Date), "Choose a future date and time.");
        }

        const string taken = "This doctor is already booked at that date and time. Choose another slot.";

        if (ModelState.IsValid && await _db.Appointments.AnyAsync(a =>
                a.DoctorId == model.DoctorId && a.Date == model.Date && a.Time == time))
            ModelState.AddModelError("", taken);

        if (ModelState.IsValid)
        {
            _db.Appointments.Add(new Appointment
            {
                DoctorId = model.DoctorId,
                PatientName = model.PatientName.Trim(),
                Date = model.Date!.Value,
                Time = time
            });
            try
            {
                await _db.SaveChangesAsync();
                TempData["Success"] = "Appointment booked.";
                return RedirectToAction(nameof(Appointments));
            }
            catch (DbUpdateException) // two users booked the same slot at once
            {
                ModelState.AddModelError("", taken);
            }
        }

        FillSlots();
        return View(model);
    }

    private void FillSlots() =>
        ViewBag.Slots = Slots.Select(s => new SelectListItem(
            s.ToString("h:mm tt", CultureInfo.InvariantCulture),
            s.ToString("HH:mm", CultureInfo.InvariantCulture))).ToList();
}
