using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem.Models
{
    public class ClassRoom
    {
        [Key]
        public int ClassId { get; set; }

        [Required, StringLength(50)]
        public string ClassName { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string Section { get; set; } = string.Empty;

        public int Capacity { get; set; } = 40;

        public ICollection<Student> Students { get; set; } = new List<Student>();
        public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
    }
}
