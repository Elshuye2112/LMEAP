namespace LMSEAPSYSTEM.Models.EAP_Module
{
    public class AcademicPerformance
    {
        public int AcademicPerformanceId { get; set; }
        public int EAPProgramId { get; set; }
        public EAPProgram EAPProgram { get; set; }
        public string Semester { get; set; }
        public decimal GPA { get; set; }
        public string Remarks { get; set; }
    }
}
