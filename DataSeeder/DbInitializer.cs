using LMSEAPSYSTEM.Models.ApplicationContext;
using LMSEAPSYSTEM.Models.Departments_and_Branches;
using LMSEAPSYSTEM.Models.Employees_Roles_and_Permissions;

namespace LMSEAPSYSTEM.DataSeeder
{
    
        public static class DbInitializer
        {
            public static void Initialize(LMSEAPDbContext context)
            {
                context.Database.EnsureCreated();

                 if (context.UserRoles.Any())
                    return;

                // ------------------------
                // 1. Roles
                // ------------------------
                var roles = new List<UserRole>
            {
                new UserRole { RoleName = "Admin" },
                new UserRole { RoleName = "HR Officer" },
                new UserRole { RoleName = "Employee" }
            };

                context.UserRoles.AddRange(roles);
                context.SaveChanges();

                // ------------------------
                // 2. Permissions
                // ------------------------
                var permissions = new List<Permission>
            {
                new Permission { Name = "Employee.View" },
                new Permission { Name = "Employee.Create" },
                new Permission { Name = "Employee.Edit" },
                new Permission { Name = "Employee.Delete" },

                new Permission { Name = "Training.View" },
                new Permission { Name = "Training.Create" },
                new Permission { Name = "Training.Edit" },
                new Permission { Name = "Training.Delete" },

                new Permission { Name = "EAP.View" },
                new Permission { Name = "EAP.Create" },
                new Permission { Name = "EAP.Edit" },
                new Permission { Name = "EAP.Delete" }
            };

                context.Permissions.AddRange(permissions);
                context.SaveChanges();

                // ------------------------
                // 3. RoleClaims (Assign Permissions)
                // ------------------------
                var adminRole = roles.First(r => r.RoleName == "Admin");
                var hrRole = roles.First(r => r.RoleName == "HR Officer");
                var employeeRole = roles.First(r => r.RoleName == "Employee");

                var roleClaims = new List<RoleClaim>();

                // Admin → all permissions
                foreach (var perm in permissions)
                {
                    roleClaims.Add(new RoleClaim
                    {
                        UserRoleId = adminRole.UserRoleId,
                        PermissionId = perm.PermissionId
                    });
                }

                // HR → limited permissions
                foreach (var perm in permissions.Where(p => !p.Name.Contains("Delete")))
                {
                    roleClaims.Add(new RoleClaim
                    {
                        UserRoleId = hrRole.UserRoleId,
                        PermissionId = perm.PermissionId
                    });
                }

                // Employee → only view
                foreach (var perm in permissions.Where(p => p.Name.EndsWith(".View")))
                {
                    roleClaims.Add(new RoleClaim
                    {
                        UserRoleId = employeeRole.UserRoleId,
                        PermissionId = perm.PermissionId
                    });
                }

                context.RoleClaims.AddRange(roleClaims);
                context.SaveChanges();

                // ------------------------
                // 4. Departments
                // ------------------------
                var departments = new List<Department>
            {
                new Department { Name = "HR" },
                new Department { Name = "IT" },
                new Department { Name = "Finance" }
            };

                context.Departments.AddRange(departments);
                context.SaveChanges();

            var district = new List<District>
            {
                new District { Name = "Head Office" },
                new District { Name = "Branch A"},
                new District { Name = "Branch B" }
            };
            var cluster = new List<Cluster>
            {
                new Cluster { Name = "Head Office" },
                new Cluster { Name = "Branch A"},
                new Cluster { Name = "Branch B"}
            };
            // ------------------------
            // 5. Branches
            // ------------------------
            var branches = new List<Branch>
            {
                new Branch { Name = "Head Office", Location = "Addis Ababa" },
                new Branch { Name = "Branch A", Location = "Bahir Dar" },
                new Branch { Name = "Branch B", Location = "Hawassa" }
            };

                context.Branches.AddRange(branches);
                context.SaveChanges();

                // ------------------------
                // 6. Sample Employee (Admin)
                // ------------------------
                var adminEmployee = new Employee
                {
                    FirstName = "System",
                    LastName = "Admin",
                    Email = "admin@eap.com",
                    Phone ="0939676767",
                    DepartmentId = departments.First().DepartmentId,
                    BranchId = branches.First().BranchId,
                    UserRoleId = adminRole.UserRoleId,
                    HireDate = DateTime.UtcNow,
                    Status = "Active"
                };

                context.Employees.Add(adminEmployee);
                context.SaveChanges();
            }
        }
    }

