using Microsoft.AspNetCore.Mvc;
using FirebaseAdmin;
using FirebaseAdmin.Auth;
using Google.Cloud.Firestore;
using System.Text;

namespace LMS.Controllers
{
    public class HODController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
