using System.Diagnostics;
using Firebase.Auth;
using LMS.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace LMS.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        FirebaseAuthProvider _firebaseAuth;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
            _firebaseAuth = new FirebaseAuthProvider(new FirebaseConfig("AIzaSyCz_GUEjGA_gw_3m2MwUvC_gA55ZuuUEdw"));
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }

        public async Task<IActionResult> RegisterUser(LoginViewModel vm)
        {
            try
            {
                //create the user
                await _firebaseAuth.CreateUserWithEmailAndPasswordAsync(vm.EmailAddress, vm.Password);

                var fribaselink = await _firebaseAuth.SignInWithEmailAndPasswordAsync(vm.EmailAddress, vm.Password);
                string accestoken = fribaselink.FirebaseToken;

                if(accestoken != null)
                {
                    HttpContext.Session.SetString("AccessToken", accestoken);
                    return RedirectToAction("Index");
                }
                else
                {
                    return View(vm);
                }
                    
            }
            catch(FirebaseAuthException ex)
            {
                var firebasex = JsonConvert.DeserializeObject<ErrorModel>(ex.RequestData);
                ModelState.AddModelError(string.Empty, firebasex.message);
                return View(vm);
            }
            //return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
