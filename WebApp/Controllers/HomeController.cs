using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApp.Models;
using WebApp.Repository;

namespace WebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly PostRepository postRepository;

        public HomeController(PostRepository postRepository)
        {
            this.postRepository = postRepository;
        }

        public IActionResult Index()
        {
            SiteProfile profile;
            List<Post> posts=postRepository.GetPostsByPart(false,0).ToList();
            GetData(out profile);

            var model = new HomePageViewModel(profile,posts);
            return View(model);
        }

        private static void GetData(out SiteProfile profile)
        {
            profile = new SiteProfile
            {
                AvatarUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRCeHUbzUuQFVQGf-9ujURQ4jgXJvMEzInbS-ck_aITCg&s=10",
                FullName = "Maksat",
                Tagline = "Product Manager",
                ShortBio = "Привет! Я начинающий IT-специалист с образованием в сфере информационных систем и технологий. Разрабатываю веб- и десктопные приложения на C# и .NET, а также увлекаюсь администрированием Windows и компьютерными сетями. В этом блоге делюсь практическим опытом, заметками по настройке систем и разборами задач из реальной разработки.",
                Email = "maksatbek036@gmail.com",
                TelegramUrl = "telegram",
                GitHubUrl = "https://github.com/Maksatbek-036?"

            };
         
        }
        
    }
}
