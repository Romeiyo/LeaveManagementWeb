using LMS.Data;
using LMS.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();

// DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity with roles
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Relax password rules for easier local testing (adjust for production)
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Cookie paths
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

var app = builder.Build();

// Seed DB (synchronously wait here in top-level program using await)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        // Run migrations (or you can comment this out if you prefer migrations via CLI)
        var db = services.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        // Run the seed method
        await SeedDataAsync(services);
    }
    catch (Exception ex)
    {
        // In production you'd log this. For now, write to console so you can see issues.
        Console.WriteLine($"Error seeding database: {ex.Message}");
        throw;
    }
}

// Configure middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Default route — show login by default
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();


// ---------------------------
// Local helper: SeedDataAsync
// ---------------------------
static async Task SeedDataAsync(IServiceProvider services)
{
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var db = services.GetRequiredService<ApplicationDbContext>();

    // Roles
    var roles = new[] { "HOD", "Supervisor" };
    foreach (var r in roles)
    {
        if (!await roleManager.RoleExistsAsync(r))
            await roleManager.CreateAsync(new IdentityRole(r));
    }

    // Password placeholders — REPLACE these strings before running in your environment
    var hodPassword = "HOD@4321";
    var supervisorPassword = "Super1234";

    // Create single HOD user
    var hodEmail = "hod@example.com";
    var hodUser = await userManager.FindByEmailAsync(hodEmail);
    if (hodUser == null)
    {
        hodUser = new ApplicationUser
        {
            UserName = hodEmail,
            Email = hodEmail,
            FirstName = "Helena",
            LastName = "Boss",
            Department = "Management",
            EmailConfirmed = true
        };

        var createHod = await userManager.CreateAsync(hodUser, hodPassword);
        if (createHod.Succeeded)
        {
            await userManager.AddToRoleAsync(hodUser, "HOD");
        }
        else
        {
            Console.WriteLine($"Failed creating HOD user: {string.Join(',', createHod.Errors.Select(e => e.Description))}");
        }
    }

    // Create single Supervisor user
    var supEmail = "supervisor@example.com";
    var supUser = await userManager.FindByEmailAsync(supEmail);
    if (supUser == null)
    {
        supUser = new ApplicationUser
        {
            UserName = supEmail,
            Email = supEmail,
            FirstName = "Sam",
            LastName = "Supervisor",
            Department = "Management",
            EmailConfirmed = true
        };

        var createSup = await userManager.CreateAsync(supUser, supervisorPassword);
        if (createSup.Succeeded)
        {
            await userManager.AddToRoleAsync(supUser, "Supervisor");
        }
        else
        {
            Console.WriteLine($"Failed creating Supervisor user: {string.Join(',', createSup.Errors.Select(e => e.Description))}");
        }
    }

    // Create 5 dummy employees (no roles). These will have leave requests.
    var dummyEmployees = new List<ApplicationUser>
    {
        new ApplicationUser { UserName = "emp1@example.com", Email = "emp1@example.com", FirstName = "Alice", LastName = "Smith", Department = "IT", EmailConfirmed = true },
        new ApplicationUser { UserName = "emp2@example.com", Email = "emp2@example.com", FirstName = "Bob", LastName = "Jones", Department = "Finance", EmailConfirmed = true },
        new ApplicationUser { UserName = "emp3@example.com", Email = "emp3@example.com", FirstName = "Carol", LastName = "Mthethwa", Department = "HR", EmailConfirmed = true },
        new ApplicationUser { UserName = "emp4@example.com", Email = "emp4@example.com", FirstName = "David", LastName = "Ngcobo", Department = "Marketing", EmailConfirmed = true },
        new ApplicationUser { UserName = "emp5@example.com", Email = "emp5@example.com", FirstName = "Eve", LastName = "Nkosi", Department = "Operations", EmailConfirmed = true }
    };

    // Create each dummy user if not present. Give them a simple password so they exist in AspNetUsers (not required to login).
    var dummyPassword = "Password123!"; // you can change or remove if you don't want them to be able to login
    foreach (var emp in dummyEmployees)
    {
        var found = await userManager.FindByEmailAsync(emp.Email);
        if (found == null)
        {
            var create = await userManager.CreateAsync(emp, dummyPassword);
            if (!create.Succeeded)
            {
                Console.WriteLine($"Failed to create dummy user {emp.Email}: {string.Join(',', create.Errors.Select(e => e.Description))}");
            }
        }
    }

    // Save pending leave requests — 1 per dummy employee
    // Make sure we don't duplicate requests on re-seed: check if LeaveRequests table already has any entries
    if (!db.LeaveRequests.Any())
    {
        // Reload the created users (so we have their Ids)
        var e1 = await userManager.FindByEmailAsync("emp1@example.com");
        var e2 = await userManager.FindByEmailAsync("emp2@example.com");
        var e3 = await userManager.FindByEmailAsync("emp3@example.com");
        var e4 = await userManager.FindByEmailAsync("emp4@example.com");
        var e5 = await userManager.FindByEmailAsync("emp5@example.com");

        var now = DateTime.UtcNow;

        var requests = new[]
        {
            new LeaveRequest { UserId = e1.Id, LeaveType = "Annual Leave", DateApplied = now.AddDays(-3), Status = "Pending" },
            new LeaveRequest { UserId = e2.Id, LeaveType = "Sick Leave", DateApplied = now.AddDays(-2), Status = "Pending" },
            new LeaveRequest { UserId = e3.Id, LeaveType = "Maternity Leave", DateApplied = now.AddDays(-10), Status = "Pending" },
            new LeaveRequest { UserId = e4.Id, LeaveType = "Bereavement Leave", DateApplied = now.AddDays(-1), Status = "Pending" },
            new LeaveRequest { UserId = e5.Id, LeaveType = "Study Leave", DateApplied = now.AddDays(-5), Status = "Pending" }
        };

        db.LeaveRequests.AddRange(requests);
        await db.SaveChangesAsync();
    }

    Console.WriteLine("Seeding complete.");
}
