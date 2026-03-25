using WebAPIBlog.Data.Entities;

namespace WebAPIBlog.Data.Interfaces
{
    public interface ICategoryRepo
    {
        List<BlogCategory> GetCategories();
    }
}
