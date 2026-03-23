namespace LMSEAPSYSTEM.Models.Training_Module
{
    public class TrainingCost
    {
        public int TrainingCostId { get; set; }
        public int TrainingProgramId { get; set; }
        public TrainingProgram TrainingProgram { get; set; }

        public decimal Amount { get; set; }
        public string CostType { get; set; } // Travel, Venue, Material
        public DateTime PaymentDate { get; set; }
    }
}
