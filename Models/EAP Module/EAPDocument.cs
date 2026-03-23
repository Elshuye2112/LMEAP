namespace LMSEAPSYSTEM.Models.EAP_Module
{
    public class EAPDocument
    {
        public int EAPDocumentId { get; set; }
        public int EAPProgramId { get; set; }
        public EAPProgram EAPProgram { get; set; }
        public string DocumentType { get; set; } // Transcript, AdmissionLetter
        public string FilePath { get; set; }
        public bool Verified { get; set; }
    }
}
