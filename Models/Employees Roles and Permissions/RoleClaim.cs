namespace LMSEAPSYSTEM.Models.Employees_Roles_and_Permissions
{
    public class RoleClaim
    {
        public int RoleClaimId { get; set; }

        public int UserRoleId { get; set; }
        public UserRole UserRole { get; set; }

        public int PermissionId { get; set; }
        public Permission Permission { get; set; }
    }
}
