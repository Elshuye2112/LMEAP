namespace LMSEAPSYSTEM.Models.EAP_Module
{
    public class FinancialSupport
    {
        public int FinancialSupportId { get; set; }
        public int EAPProgramId { get; set; }
        public EAPProgram EAPProgram { get; set; }
        public decimal Amount { get; set; }
        public string SupportType { get; set; } // Scholarship, Loan
        public string Status { get; set; } // Approved, Pending, Rejected
    }
}
