using BL;

namespace BL { 
    public interface IPostRepository
    {
        Post Create(Post post);
        Post[] GetAll();
        Post[] GetAllByQuery(string query);
        Post GetById(int id);
        int? GetNext(int id);
        Post[] GetPostsByPart(bool ascending = false, int skip = 0, int take = 3);
        int? GetPrevious(int id);
        Post[] GetSortedByDate(bool ascending);
        void Update(Post post);
    }
}