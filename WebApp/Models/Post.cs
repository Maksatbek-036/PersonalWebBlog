namespace WebApp.Models
{
    public class Post
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Slug { get; set; }
        public string Summary { get; set; }
        public string Content { get; set; }
        public bool IsPublished { get; set; }
        public int ReadingTime { get; set; }
        public DateTime Created { get ; set; }
        public DateTime Updated { get; set; }
        public virtual IList<Tag> Tags{ get; set; }
        


    }
}