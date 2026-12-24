using System.ComponentModel.DataAnnotations;

namespace HospitalSystem.Models;

public class BookViewModel
{
    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }

    [Required(ErrorMessage = "Enter the patient name.")]
    [StringLength(100)]
    [Display(Name = "Patient Name")]
    public string PatientName { get; set; } = "";

    [Required(ErrorMessage = "Choose a date.")]
    [DataType(DataType.Date)]
    [Display(Name = "Appointment Date")]
    public DateOnly? Date { get; set; }

    [Required(ErrorMessage = "Choose a time.")]
    [Display(Name = "Appointment Time")]
    public string Time { get; set; } = "";
}
