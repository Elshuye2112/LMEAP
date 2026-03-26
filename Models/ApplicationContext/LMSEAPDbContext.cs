using LMSEAPSYSTEM.Interfaces;
using LMSEAPSYSTEM.Models.Audit_Logs;
using LMSEAPSYSTEM.Models.Departments_and_Branches;
using LMSEAPSYSTEM.Models.EAP_Module;
using LMSEAPSYSTEM.Models.Employees_Roles_and_Permissions;
using LMSEAPSYSTEM.Models.Training_Module;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace LMSEAPSYSTEM.Models.ApplicationContext
{
    public class LMSEAPDbContext:DbContext
    {
        private readonly ICurrentUserService _currentUser;
        public LMSEAPDbContext(DbContextOptions<LMSEAPDbContext> options, ICurrentUserService currentUser) : base(options) {
            _currentUser = currentUser;
        
        }
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var auditLogs = new List<AuditLog>();

            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.Entity is AuditLog || entry.State == EntityState.Detached || entry.Entity is RoleClaim)
                    continue;

                var audit = new AuditLog
                {
                    UserId = _currentUser.UserId,
                    IpAddress = _currentUser.IpAddress,
                    EntityName = entry.Entity.GetType().Name,
                    Timestamp = DateTime.UtcNow
                };

                var keyProp = entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey());
                if (keyProp != null)
                    audit.EntityId = keyProp.CurrentValue?.ToString();

                switch (entry.State)
                {
                    case EntityState.Added:
                        audit.Action = "Create";
                        audit.NewValues = Serialize(entry.CurrentValues);
                        break;
                    case EntityState.Modified:
                        audit.Action = "Update";
                        audit.OldValues = Serialize(entry.OriginalValues);
                        audit.NewValues = Serialize(entry.CurrentValues);
                        break;
                    case EntityState.Deleted:
                        audit.Action = "Delete";
                        audit.OldValues = Serialize(entry.OriginalValues);
                        break;
                }

                auditLogs.Add(audit);
            }

            var result = await base.SaveChangesAsync(cancellationToken);

            if (auditLogs.Any())
            {
                AuditLogs.AddRange(auditLogs);
                await base.SaveChangesAsync(cancellationToken);
            }

            return result;
        }

        private string Serialize(PropertyValues values)
        {
            var dict = new Dictionary<string, object>();
            foreach (var prop in values.Properties)
                dict[prop.Name] = values[prop];

            return System.Text.Json.JsonSerializer.Serialize(dict);
        }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<RoleClaim> RoleClaims { get; set; }
        public DbSet<EAPDocument> EAPDocuments { get; set; }
        public DbSet<EAPProgram> EAPPrograms { get; set; }
        public DbSet<AcademicPerformance> AcademicPerformances { get; set; }
        public DbSet<FinancialSupport> FinancialSupports { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<TrainingCost> TrainingCosts { get; set; }
        public DbSet<TrainingParticipant> TrainingParticipants { get; set; }
        public DbSet<TrainingProgram> TrainingPrograms { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<District> Districts { get; set; }
        public DbSet<Cluster> Clusters { get; set; }    
        // -------------------- OnModelCreating --------------------
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // -------------------- Employee --------------------
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.UserRole)
                .WithMany(r => r.Employees)
                .HasForeignKey(e => e.UserRoleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Branch)
                .WithMany(b => b.Employees)
                .HasForeignKey(e => e.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            // -------------------- Roles & Permissions --------------------
            modelBuilder.Entity<RoleClaim>()
                .HasOne(rc => rc.UserRole)
                .WithMany(r => r.RoleClaims)
                .HasForeignKey(rc => rc.UserRoleId);

            modelBuilder.Entity<RoleClaim>()
                .HasOne(rc => rc.Permission)
                .WithMany()
                .HasForeignKey(rc => rc.PermissionId);

            // -------------------- Training --------------------
            modelBuilder.Entity<TrainingParticipant>()
                .HasOne(tp => tp.Employee)
                .WithMany(e => e.Trainings)
                .HasForeignKey(tp => tp.EmployeeId);

            modelBuilder.Entity<TrainingParticipant>()
                .HasOne(tp => tp.TrainingProgram)
                .WithMany(t => t.Participants)
                .HasForeignKey(tp => tp.TrainingProgramId);

            modelBuilder.Entity<TrainingCost>()
                .HasOne(tc => tc.TrainingProgram)
                .WithMany(t => t.Costs)
                .HasForeignKey(tc => tc.TrainingProgramId);

            // -------------------- EAP --------------------
            modelBuilder.Entity<EAPProgram>()
                .HasOne(eap => eap.Employee)
                .WithMany(e => e.EAPPrograms)
                .HasForeignKey(eap => eap.EmployeeId);

            modelBuilder.Entity<EAPDocument>()
                .HasOne(d => d.EAPProgram)
                .WithMany(eap => eap.Documents)
                .HasForeignKey(d => d.EAPProgramId);

            modelBuilder.Entity<AcademicPerformance>()
                .HasOne(gpa => gpa.EAPProgram)
                .WithMany(eap => eap.AcademicPerformances)
                .HasForeignKey(gpa => gpa.EAPProgramId);

            modelBuilder.Entity<FinancialSupport>()
                .HasOne(f => f.EAPProgram)
                .WithMany(eap => eap.FinancialSupports)
                .HasForeignKey(f => f.EAPProgramId);

            // -------------------- Departments & Branches --------------------
            modelBuilder.Entity<Department>()
                .HasMany(d => d.Employees)
                .WithOne(e => e.Department);

            modelBuilder.Entity<Branch>()
                .HasMany(b => b.Employees)
                .WithOne(e => e.Branch);
            modelBuilder.Entity<Branch>()
                .HasOne(b => b.Cluster);

            modelBuilder.Entity<Cluster>()
                .HasOne(b => b.District);
                
       
        }
    }
}
