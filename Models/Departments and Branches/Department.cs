using LMSEAPSYSTEM.Models.Employees_Roles_and_Permissions;

namespace LMSEAPSYSTEM.Models.Departments_and_Branches
{
    public class Department
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; }
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
