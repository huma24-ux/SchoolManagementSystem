using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, Phone]
        public string Phone { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        public string Gender { get; set; } = "Male";

        [Required, StringLength(200)]
        public string Address { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string GuardianName { get; set; } = string.Empty;

        [Required, Phone]
        public string GuardianPhone { get; set; } = string.Empty;

        public DateTime AdmissionDate { get; set; } = DateTime.Now;

        public string RollNumber { get; set; } = string.Empty;

        public string? PhotoPath { get; set; }

        public int ClassId { get; set; }
        public ClassRoom? ClassRoom { get; set; }

        public string? ApplicationUserId { get; set; }
        public ApplicationUser? ApplicationUser { get; set; }

        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public ICollection<Result> Results { get; set; } = new List<Result>();
        public ICollection<Fee> Fees { get; set; } = new List<Fee>();
    }
}
