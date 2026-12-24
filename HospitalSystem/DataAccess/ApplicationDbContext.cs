using HospitalSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalSystem.DataAccess;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // The database refuses a double booking
        b.Entity<Appointment>().HasIndex(a => new { a.DoctorId, a.Date, a.Time }).IsUnique();

        b.Entity<Doctor>().HasData(
            new Doctor { Id = 1, Name = "Dr Ahmed Hassan", Specialization = "Cardiology", Img = "doctor1.jpg" },
            new Doctor { Id = 2, Name = "Dr Ali Mohamed", Specialization = "Dentist", Img = "doctor2.jpg" },
            new Doctor { Id = 3, Name = "Dr Mohamed Khaled", Specialization = "Dermatology", Img = "doctor3.jpg" },
            new Doctor { Id = 4, Name = "Dr Nour Hassan", Specialization = "Orthopedics", Img = "doctor4.jpg" },
            new Doctor { Id = 5, Name = "Dr Karim Adel", Specialization = "Neurology", Img = "doctor5.jpg" },
            new Doctor { Id = 6, Name = "Dr Samir Ibrahim", Specialization = "Pediatrics", Img = "doctor6.jpg" });
    }
}
