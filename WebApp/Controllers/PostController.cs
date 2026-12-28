using BL;

using Microsoft.AspNetCore.Mvc;



namespace WebApp.Controllers
{
    public class PostController : Controller
    {
        private readonly IPostRepository postRepository;
        private readonly ITagRepository tagRepository;



        public PostController(IPostRepository postRepository, ITagRepository tagRepository)
        {
            this.postRepository = postRepository;
            this.tagRepository = tagRepository;
        }

        public IActionResult Create(string title, string content, List<int> tagIds, bool isPublished)
        {
            var tags = tagIds.Select(id => tagRepository.GetById(id)).ToList();
            var post = new Post()
           {
               Title = title,
               Content = content,
               IsPublished = isPublished,
               Created = DateTime.Now,
               Updated = DateTime.Now,
               Tags = tags

            };
            postRepository.Create(post);
return RedirectToAction("Index","Admin");
        }
        public IActionResult Edit(int id)
        {
            var model = postRepository.GetById(id);

            return View("PostPanel",model);
          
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
