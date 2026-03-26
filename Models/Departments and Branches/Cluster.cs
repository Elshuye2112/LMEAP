namespace LMSEAPSYSTEM.Models.Departments_and_Branches
{
    public class Cluster
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int DistrictId { get; set; }
        public District District { get; set; }
    }
}
