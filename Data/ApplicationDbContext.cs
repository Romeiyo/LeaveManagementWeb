using LMS.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LMS.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<LeaveRequest> LeaveRequests { get; set; }

        // OPTIONAL: Only include this if you want to customize SaveChangesAsync
        // public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        // {
        //     return base.SaveChangesAsync(cancellationToken);
        // }
    }
}
