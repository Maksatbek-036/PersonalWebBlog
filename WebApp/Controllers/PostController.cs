using Microsoft.AspNetCore.Mvc;
using WebApp.Models;
using WebApp.Repository;

namespace WebApp.Controllers
{
    public class PostController : Controller
    {
        private readonly PostRepository postRepository;

        public PostController(PostRepository postRepository)
        {
            this.postRepository = postRepository;
        }

        public IActionResult Index()
        {
            var model = postRepository.GetAll();
            return View(model);
        }

        public IActionResult Detail(int id)
        {
            var model = postRepository.GetById(id);
           
            return View("PostDetail", model);
        }
      public IActionResult Sort(bool ascending)
        {
            var model = postRepository.GetSortedByDate(ascending);
            return View("_PostList", model);
        }
        public IActionResult LoadPosts(bool ascending,int skip)
        {
            var model = postRepository.GetPostsByPart(ascending,skip);
            if (model.Count()==0)
            {
                return Content("");
            }
            return View("_PostList", model);
        }



        private SiteProfile GetData()
        {
           var profile = new SiteProfile
            {
                AvatarUrl = "maks.jfif",
                FullName = "Maksat",
                Tagline = "Product Manager",
                ShortBio = "Привет! Я начинающий IT-специалист с образованием в сфере информационных систем и технологий. Разрабатываю веб- и десктопные приложения на C# и .NET, а также увлекаюсь администрированием Windows и компьютерными сетями. В этом блоге делюсь практическим опытом, заметками по настройке систем и разборами задач из реальной разработки.",
                Email = "maksatbek036@gmail.com",
                TelegramUrl = "telegram",
                GitHubUrl = "https://github.com/Maksatbek-036?"

            };
            return profile;

        }



    }
}
