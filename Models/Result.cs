using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem.Models
{
    public class Result
    {
        public int ResultId { get; set; }

        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public int ExamId { get; set; }
        public Exam? Exam { get; set; }

        public int MarksObtained { get; set; }

        public string Grade { get; set; } = string.Empty;

        public string Remarks { get; set; } = string.Empty;
    }
}
