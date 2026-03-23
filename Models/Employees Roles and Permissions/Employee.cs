using LMSEAPSYSTEM.Models.Departments_and_Branches;
using LMSEAPSYSTEM.Models.EAP_Module;
using LMSEAPSYSTEM.Models.Training_Module;
using System.ComponentModel.DataAnnotations;

namespace LMSEAPSYSTEM.Models.Employees_Roles_and_Permissions
{
    public class Employee
    {
        public int EmployeeId { get; set; }
                [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
                // Foreign Keys
        public int DepartmentId { get; set; }
        public Department Department { get; set; }
        public int BranchId { get; set; }
        public Branch Branch { get; set; }
        public int UserRoleId { get; set; }
        public UserRole UserRole { get; set; }
        public DateTime HireDate { get; set; }
        public string Status { get; set; } // Active, Inactive, etc.
                // Navigation
        public ICollection<TrainingParticipant> Trainings { get; set; } = new List<TrainingParticipant>();
        public ICollection<EAPProgram> EAPPrograms { get; set; } = new List<EAPProgram>();
    }
}
