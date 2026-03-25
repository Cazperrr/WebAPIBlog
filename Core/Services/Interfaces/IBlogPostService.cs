using WebAPIBlog.Data.Entities;

namespace WebAPIBlog.Core.Services.Interfaces
{
    public interface IBlogPostService
    {
        bool Create(BlogPost post, int userId);
        bool Update(BlogPost post, int userId);
        bool Delete(BlogPost post, int userId);
    }
}
