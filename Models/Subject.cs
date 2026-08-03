using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }

        [Required, StringLength(100)]
        public string SubjectName { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string SubjectCode { get; set; } = string.Empty;

        public int ClassId { get; set; }
        public ClassRoom? ClassRoom { get; set; }

        public int? TeacherId { get; set; }
        public Teacher? Teacher { get; set; }
    }
}
