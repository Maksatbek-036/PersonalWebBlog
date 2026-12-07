using Microsoft.AspNetCore.Mvc;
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

            return View();
        }
        public IActionResult Detail(int id)
        {
            var model = postRepository.GetById(id);
            return View("PostDetail", model);
        }
        
    }
}
