using BL;
using WebApp.Models;

namespace WebApp.Repository
{
    public class TagRepository : ITagRepository
    {
        private readonly Tag[] tags = new[]
        {
            new Tag { Id = 1,Name="Docker",Slug="Docker" },
            new Tag { Id = 2,Name="C#",Slug="csharp" },
            new Tag { Id = 3,Name="ASP.NET",Slug="asp.netcore" },
            new Tag { Id = 4,Name="Android",Slug="adnroid" },
            new Tag { Id = 6,Name="Android",Slug="android1" },
            new Tag { Id = 5,Name="Gadjet",Slug="electronics" }
        };

        public Tag[] GetAll()
        {
            return tags;
        }

        public Tag GetById(int tagId)
        {
            
            if(tagId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(tagId), "Tag ID must be greater than zero.");
            }
            return tags.First(t => t.Id == tagId);
        }

        public Tag GetBySlag(string slug)
        {
            var result = tags.SingleOrDefault(t => t.Slug == slug);
            return result;
        }

       

    }
}