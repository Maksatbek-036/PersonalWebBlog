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
           if(model== null)
            {
                return NotFound();
            }
            ViewBag.PreviousId = postRepository.GetPrevious(id);
            ViewBag.NextId = postRepository.GetNext(id);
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






    }
}
