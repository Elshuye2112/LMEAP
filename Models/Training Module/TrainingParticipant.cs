using LMSEAPSYSTEM.Models.Employees_Roles_and_Permissions;

namespace LMSEAPSYSTEM.Models.Training_Module
{
    public class TrainingParticipant
    {
        public int TrainingParticipantId { get; set; }

        public int TrainingProgramId { get; set; }
        public TrainingProgram TrainingProgram { get; set; }

        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }

        public string AttendanceStatus { get; set; } // Present, Absent
        public string Feedback { get; set; }
    }
}
