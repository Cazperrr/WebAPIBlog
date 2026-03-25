using WebAPIBlog.Data.Entities;

namespace WebAPIBlog.Data.Interfaces
{
    public interface IBlogCommentRepo
    {
        void CreateComment(BlogComment comment);
        List<BlogComment> GetByPostId(int postId);
        BlogComment? GetById(int id);
        void Delete(BlogComment comment);
    }
}
