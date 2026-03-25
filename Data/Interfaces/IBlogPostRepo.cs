using WebAPIBlog.Data.Entities;

namespace WebAPIBlog.Data.Interfaces
{
    public interface IBlogPostRepo
    {
        List<BlogPost> GetAll();
        BlogPost GetById(int id);

        void Create(BlogPost post);
        void Update(BlogPost post);
        void Delete(BlogPost post);

        List<BlogPost> Search(int? categoryId, string? title);
    }
}
