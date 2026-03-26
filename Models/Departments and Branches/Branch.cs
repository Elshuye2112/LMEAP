using LMSEAPSYSTEM.Models.Employees_Roles_and_Permissions;

namespace LMSEAPSYSTEM.Models.Departments_and_Branches
{
    public class Branch
    {
        public int BranchId { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public int ClusterId { get; set; }
        public Cluster Cluster { get; set; }
        //public District District { get; set; } = new District();
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
