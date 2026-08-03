using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem.Models
{
    public enum AttendanceStatus { Present, Absent, Leave, Late }

    public class Attendance
    {
        public int AttendanceId { get; set; }

        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public int ClassId { get; set; }
        public ClassRoom? ClassRoom { get; set; }

        [Required]
        public DateTime Date { get; set; } = DateTime.Today;

        public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;

        public string? Remarks { get; set; }
    }
}
