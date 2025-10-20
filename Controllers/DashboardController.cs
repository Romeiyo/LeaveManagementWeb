using LMS.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace LMS.Controllers
{
    [Authorize(Roles = "HOD,Supervisor")]
    public class DashboardController : Controller

    {
        private const int V = 1;
        private readonly ApplicationDbContext context;

        public DashboardController(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<IActionResult> Index()
        {
            var pending = await context.LeaveRequests
                .Where(l => l.Status == LeaveStatus.Pending)
                .Include(l => l.Employee)
                .ToListAsync();
            return View(pending);
        }

        public async Task<IActionResult> Profile(int id)
        {
            var req = await context.LeaveRequests
                .Include(l => l.Employee)
                .FirstOrDefaultAsync(l => l.Id == id);
            if (req == null) return NotFound();
            return View(req);
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var req = await context.LeaveRequests.FindAsync(id);
            if (req == null) return NotFound();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            var req = await context.LeaveRequests.FindAsync(id);
            if (req == null) return NotFound();
            req.Status = LeaveStatus.Rejected;
            await context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
