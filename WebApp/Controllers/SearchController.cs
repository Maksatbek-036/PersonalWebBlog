using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApp.Repository;

namespace WebApp.Controllers
{
    public class SearchController : Controller
    {
        private readonly PostRepository postRepository;
        public SearchController(PostRepository postRepository   )
        {
            this.postRepository = postRepository;
        }

     
        public IActionResult Index(string query)
        {
            var model = postRepository.GetAllByQuery(query);
            return View( model);
        }
    }
}
