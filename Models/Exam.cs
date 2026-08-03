using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem.Models
{
    public class Exam
    {
        public int ExamId { get; set; }

        [Required, StringLength(100)]
        public string ExamName { get; set; } = string.Empty;

        public int ClassId { get; set; }
        public ClassRoom? ClassRoom { get; set; }

        public int SubjectId { get; set; }
        public Subject? Subject { get; set; }

        public DateTime ExamDate { get; set; }

        public int TotalMarks { get; set; } = 100;

        public int PassingMarks { get; set; } = 40;

        public ICollection<Result> Results { get; set; } = new List<Result>();
    }
}
