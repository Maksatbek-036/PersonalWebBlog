using BL;
using WebApp.Models;

namespace WebApp.Repository
{
    public class PostRepository : IPostRepository
    {

        private Post[] posts = new Post[]{
    new Post()
    {
        Id = 1,
        Title = "Введение в ASP.NET Core",
        Slug = "vvedenie-v-aspnet-core",
        Summary = "Разбираем базовую архитектуру современного веб-фреймворка от Microsoft и создаем первое приложение.",
        Content = "Полный текст статьи про ASP.NET Core...",
        IsPublished = true,
        Created = DateTime.Now.AddDays(-10),
        Updated = DateTime.Now.AddDays(-8),
        Tags = new List<Tag>
        {
             new Tag { Id = 3,Name="ASP.NET",Slug="asp.netcore" },
        }
    },
    new Post()
    {
        Id = 2,
        Title = "Топ-5 советов по оптимизации SQL-запросов",
        Slug = "top-5-sovetov-sql",
        Summary = "Как использовать индексы и избегать проблем с производительностью при работе с большими базами данных.",
        Content = "Подробный разбор планов выполнения запросов и индексов...",
        IsPublished = true,
        Created = DateTime.Now.AddMonths(-1),
        Updated = DateTime.Now.AddDays(-5),
        Tags = new List<Tag>
        {
            new Tag { Id = 4,Name="Android",Slug="adnroid" }
        }
    },
    new Post()
    {
        Id = 3,
        Title = "Основы работы с Git для начинающих",
        Slug = "osnovy-git",
        Summary = "Пошаговое руководство по ветвлению, слиянию и разрешению конфликтов в командной разработке.",
        Content = "Разбираем команды git init, commit, push и pull...",
        IsPublished = true,
        Created = DateTime.Now.AddYears(-2),
        Updated = DateTime.Now.AddDays(-1),
        Tags = new List<Tag>
        {
            new Tag { Id = 1,Name="Docker",Slug="Docker" },
            new Tag { Id = 2,Name="C#",Slug="csharp" },
        }
    },
    new Post()
    {
        Id = 4,
        Title = "Черновик будущей статьи про Docker",
        Slug = "chernovik-docker",
        Summary = "Эта статья еще не готова, поэтому она не должна отображаться на главной странице.",
        Content = "В процессе написания...",
        IsPublished = false,
        Created = DateTime.Now.AddMonths(-5),
        Updated = DateTime.Now,
        Tags = new List<Tag>
        {
           new Tag { Id = 5,Name="Gadjet",Slug="electronics" }
        }
    }
    ,
    new Post()
    {
         Id = 5,
        Title = "Черновик будущей статьи про Docker",
        Slug = "chernovik-docker",
        Summary = "Эта статья еще не готова, поэтому она не должна отображаться на главной странице.",
        Content = "В процессе написания...",
        IsPublished = true,
        Created = DateTime.Now.AddMonths(-9),
        Updated = DateTime.Now,
        Tags = new List<Tag>
        {
           new Tag { Id = 5,Name="Gadjet",Slug="electronics" }
        }
    },
    new Post()
    {
         Id = 6,
        Title = "Черновик будущей статьи про Docker",
        Slug = "chernovik-docker",
        Summary = "Эта статья еще не готова, поэтому она не должна отображаться на главной странице.",
        Content = "В процессе написания...",
        IsPublished = true,
        Created = DateTime.Now.AddMonths(-26),
        Updated = DateTime.Now,
        Tags = new List<Tag>
        {
            new Tag { Id = 5,Name="Gadjet",Slug="electronics" }
        }
    }
};


        public PostRepository()
        {
            this.posts = GetAll();
        }

        public Post[] GetAll()
        {
            var res = from p in posts
                      where p.IsPublished == true
                      select p;

            return res.ToArray();
        }
        public Post GetById(int id)
        {
            return posts.FirstOrDefault(p => p.Id == id);

        }
        public int? GetPrevious(int id)
        {
            var sortedPosts = GetSortedByDate(true);
            var currentIndex = Array.FindIndex(sortedPosts, p => p.Id == id);
            if (currentIndex > 0)
            {
                return sortedPosts[currentIndex - 1].Id;
            }
            return null;
        }
        public int? GetNext(int id)
        {
            var sortedPosts = GetSortedByDate(true);
            var currentIndex = Array.FindIndex(sortedPosts, p => p.Id == id);
            if (currentIndex < sortedPosts.Length - 1)
            {
                return sortedPosts[currentIndex + 1].Id;
            }
            return null;
        }

        public Post[] GetSortedByDate(bool ascending)
        {
            if (ascending)
            {

                return posts.OrderBy(p => p.Created).ToArray();
            }
            else
            {

                return posts.OrderByDescending(p => p.Created).ToArray();
            }
        }
        public Post[] GetPostsByPart(bool ascending = false, int skip = 0, int take = 3)
        {
            var result = GetAll();
            result = GetSortedByDate(ascending);
            result = result.Skip(skip).Take(take).ToArray();
            return result;
        }

        public Post[] GetAllByQuery(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return new Post[0];
            }
            query = query.ToLower();
            var result = from p in posts
                         where p.IsPublished == true && (p.Title.ToLower().Contains(query) || p.Tags.Any(t => t.Name.ToLower() == query))
                         select p;
            return result.ToArray();

        }

        public Post Create(Post post)
        {
            if (post == null)
            {
                throw new ArgumentNullException(nameof(post));
            }
            int lastId = posts.Length - 1;

            posts[lastId] = post;
            return post;
        }

        public void Update(Post post)
        {
            if (post == null)
            {
                throw new ArgumentNullException(nameof(post));
            }

            if (posts.Any(p => p.Id == post.Id))
            {
                var index = Array.FindIndex(posts, p => p.Id == post.Id);
                posts[index] = post;
            }
        }
    }
}
