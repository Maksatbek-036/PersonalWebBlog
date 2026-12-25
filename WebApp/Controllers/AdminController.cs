using Microsoft.AspNetCore.Mvc;
using WebApp.Models;

namespace WebApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly IConfiguration _configuration;

        public AdminController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Login(string username,string password)
        {
            Dictionary<string, string> model = new Dictionary<string, string>();
            var admin = new Admin()
            {
                Name = _configuration["BlogCredentials:Login"],
                Password = _configuration["BlogCredentials:Password"]
            };

            if(username!=null || password != null)
            {
                if(username!=admin.Name || password != admin.Password)
                {
                model.Add("LoginError", "Неверный логин или пароль");
                }
                else
                {
                    
                    return RedirectToAction("Index");
                }
            }
            return View(model);
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
