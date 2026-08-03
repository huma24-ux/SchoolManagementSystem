using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem.Models
{
    public enum FeeStatus { Paid, Unpaid, Partial }

    public class Fee
    {
        public int FeeId { get; set; }

        public int StudentId { get; set; }
        public Student? Student { get; set; }

        [Required, StringLength(100)]
        public string FeeType { get; set; } = string.Empty;

        public decimal AmountDue { get; set; }

        public decimal AmountPaid { get; set; }

        public DateTime DueDate { get; set; }

        public DateTime? PaidDate { get; set; }

        public FeeStatus Status { get; set; } = FeeStatus.Unpaid;

        public string Month { get; set; } = string.Empty;
    }
}
