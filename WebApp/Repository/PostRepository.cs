using WebApp.Models;

namespace WebApp.Repository
{
    public class PostRepository
    {

        private Post[] posts = new Post[]
{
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
            new Tag { Name = "C#" },
            new Tag { Name = "ASP.NET" }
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
        Created = DateTime.Now.AddDays(-5),
        Updated = DateTime.Now.AddDays(-5),
        Tags = new List<Tag>
        {
            new Tag { Name = "SQL" },
            new Tag { Name = "Базы данных" }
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
        Created = DateTime.Now.AddDays(-2),
        Updated = DateTime.Now.AddDays(-1),
        Tags = new List<Tag>
        {
            new Tag { Name = "Git" },
            new Tag { Name = "Инструменты" }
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
        Created = DateTime.Now,
        Updated = DateTime.Now,
        Tags = new List<Tag>
        {
            new Tag { Name = "Docker" }
        }
    }
};




        public Post[] GetAll()
        {
            
                return this.posts;
        }
        public Post GetById(int id)
        {
            var post = posts.FirstOrDefault(p=>p.Id==id);
           
            return post;

        }
    }
}
