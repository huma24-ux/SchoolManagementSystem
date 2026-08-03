namespace SchoolManagementSystem.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalStudents { get; set; }
        public int TotalTeachers { get; set; }
        public int TotalClasses { get; set; }
        public int TotalSubjects { get; set; }
        public decimal TotalFeesCollected { get; set; }
        public decimal TotalFeesPending { get; set; }
        public int PresentToday { get; set; }
        public int AbsentToday { get; set; }
        public List<UpcomingExamVM> UpcomingExams { get; set; } = new();
    }

    public class UpcomingExamVM
    {
        public string ExamName { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public DateTime ExamDate { get; set; }
    }
}
