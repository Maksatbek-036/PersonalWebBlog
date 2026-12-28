using BL;

using Microsoft.AspNetCore.Mvc;


namespace WebApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly IConfiguration configuration;
        private readonly ITagRepository tagRepository;

        public AdminController(IConfiguration configuration, ITagRepository tagRepository)
        {
            this.configuration = configuration;
            this.tagRepository = tagRepository;
        }

        public IActionResult Login(string username,string password)
        {
            Dictionary<string, string> model = new Dictionary<string, string>();
            var admin = new Admin()
            {
                Name = configuration["Admin:Login"],
                Password = configuration["Admin:Password"]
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
        public IActionResult PostPanel()
        {

            var model= tagRepository.GetAll();
            return View(model);
        }

    }
}
