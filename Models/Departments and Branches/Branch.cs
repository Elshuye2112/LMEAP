using LMSEAPSYSTEM.Models.Employees_Roles_and_Permissions;

namespace LMSEAPSYSTEM.Models.Departments_and_Branches
{
    public class Branch
    {
        public int BranchId { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
