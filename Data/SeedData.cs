using LMS.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LMS.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider service)
        {
            using var scope = service.CreateScope();
            var sp = scope.ServiceProvider;
            var context = sp.GetRequiredService<ApplicationDbContext>();
            var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = sp.GetRequiredService<RoleManager<RoleManager>>();

            await context.Database.MigrateAsync();

            // Roles

            var roles = new[] { "HOD", "Supervisor" };
            foreach (var r in roles)
            {
                if (!await roleManager.RoleExistsAsync(r))
                    await roleManager.CreateAsync(new IdentityRole(r));
            }

            // dummy Employees

            var employees = new[]
            {
                new ApplicationUser { UserName = "alice@example.com", Email = "alice@example.com", FirstName = "Alice", LastName = "Smith", Department = "IT" },
                new ApplicationUser { UserName = "bob@example.com", Email = "bob@example.com", FirstName = "Bob", LastName = "Jones", Department = "Finance" },
                new ApplicationUser { UserName = "carol@example.com", Email = "carol@example.com", FirstName = "Carol", LastName = "Mthethwa", Department = "HR" },
                new ApplicationUser { UserName = "david@example.com", Email = "david@example.com", FirstName = "David", LastName = "Ngcobo", Department = "Logistics" },
                new ApplicationUser { UserName = "eve@example.com", Email = "eve@example.com", FirstName = "Eve", LastName = "Nkosi", Department = "Operations" }
            };
            foreach (var emp in employees)
            {
                var exists = await userManager.FindByEmailAsync(emp.Email);
                if (exists == null)
                {
                    await userManager.CreateAsync(emp, 'password123!');
                }
            }

            //supervior and HOD users
            var hod = new ApllicationUser { UserName = "hod@example.com", Email = "hod@example.com", FirstName = "Helena", LastName = "Boss", Department = "Management" };
            var sup = new ApplicationUser { UserName = "super@example.com", Email = "super@example.com", FirstName = "Sam", LastName = "Supervisor", Department = "Management" };

            if (await userManager.FindByEmailAsync(hod.Email) == null)
            {
                await userManager.CreateAsync(hod, "Password123!");
                await userManager.AddToRoleAsync(hod, "HOD");
            }
            if (await userManager.FindByEmailAsync(sup.Email) == null)
            {
                await userManager.CreateAsync(sup, "Password123!");
                await userManager.AddToRoleAsync(hod, "HOD");
            }
            if (await userManager.FindByEmailAsync(sup.Email) == null)
            {
                await userManager.CreateAsync(sup, "Password123!");
                await userManager.AddToRoleAsync(sup, "Supervisor");
            }

            if (!context.LeaveRequests.Any())
            {
                var alice = await userManager.FindByEmailAsync("alice@example.com");
                var bob = await userManager.FindByEmailAsync("bob@example.com");
                var carol = await userManager.FindByEmailAsync("carol@example.com");
                var david = await userManager.FindByEmailAsync("david@example.com");
                var eve = await userManager.FindByEmailAsync("eve@example.com");

                var now = DateTime.UtcNow;
                context.LeaveRequests.AddRange(
                new LeaveRequest { EmployeeId = alice.Id, LeaveType = "Annual Leave", DateApplied = now.AddDays(-3), Status = LeaveStatus.Pending },
                new LeaveRequest { EmployeeId = bob.Id, LeaveType = "Sick Leave", DateApplied = now.AddDays(-2), Status = LeaveStatus.Pending },
                new LeaveRequest { EmployeeId = carol.Id, LeaveType = "Maternity Leave", DateApplied = now.AddDays(-10), Status = LeaveStatus.Pending },
                new LeaveRequest { EmployeeId = david.Id, LeaveType = "Bereavement Leave", DateApplied = now.AddDays(-1), Status = LeaveStatus.Pending },
                new LeaveRequest { EmployeeId = eve.Id, LeaveType = "Study Leave", DateApplied = now.AddDays(-5), Status = LeaveStatus.Pending }
                );

                await context.SaveChangesAsync();

            }
        }
    }
}
