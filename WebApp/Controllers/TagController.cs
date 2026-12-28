using BL;
using Microsoft.AspNetCore.Mvc;
using WebApp.Repository;

namespace WebApp.Controllers
{
    public class TagController : Controller
    {
        private readonly IPostRepository postRepository;
        private readonly ITagRepository tagRepository;

     

        public TagController(IPostRepository postRepository, ITagRepository tagRepository) 
        {
            this.tagRepository = tagRepository;
            this.postRepository = postRepository;
        }

        public IActionResult Index(string slug)
        {
            var tag = tagRepository.GetBySlag(slug);
            if (tag == null)
            {
                return NotFound();
            }
            var posts = postRepository.GetAll();
            var model = from p in posts
                        where p.Tags.Any(t => t.Id == tag.Id)
                        select p;
            return View(model);
        }
    }
}
