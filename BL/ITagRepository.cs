namespace BL
{
    public interface ITagRepository
    {
        Tag[] GetAll();
        Tag GetById(int tagId);
        Tag GetBySlag(string slug);
    }
}