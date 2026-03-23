namespace LMSEAPSYSTEM.Models.Employees_Roles_and_Permissions
{
    public class UserRole
    {
        public int UserRoleId { get; set; }
        public string RoleName { get; set; } // Admin, HR Officer, Employee

        public ICollection<RoleClaim> RoleClaims { get; set; } = new List<RoleClaim>();
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
