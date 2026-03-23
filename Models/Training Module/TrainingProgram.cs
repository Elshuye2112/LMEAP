namespace LMSEAPSYSTEM.Models.Training_Module
{
    public class TrainingProgram
    {
        public int TrainingProgramId { get; set; }
        public string Name { get; set; }
        public string Provider { get; set; }
        public string Venue { get; set; }
        public string Facilitator { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } // Planned, Completed, Cancelled
        public decimal Budget { get; set; }

        public ICollection<TrainingParticipant> Participants { get; set; } = new List<TrainingParticipant>();
        public ICollection<TrainingCost> Costs { get; set; } = new List<TrainingCost>();
    }
}
