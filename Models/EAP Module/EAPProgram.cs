using LMSEAPSYSTEM.Models.Employees_Roles_and_Permissions;

namespace LMSEAPSYSTEM.Models.EAP_Module
{
    public class EAPProgram
    {
        public int EAPProgramId { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
        public string ProgramName { get; set; }
        public string Institution { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } // Ongoing, Completed, Cancelled
        public ICollection<EAPDocument> Documents { get; set; } = new List<EAPDocument>();
        public ICollection<AcademicPerformance> AcademicPerformances { get; set; } = new List<AcademicPerformance>();
        public ICollection<FinancialSupport> FinancialSupports { get; set; } = new List<FinancialSupport>();
    }
}
