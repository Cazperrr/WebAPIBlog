using WebAPIBlog.Core.Enum;

namespace WebAPIBlog.Core.Services.Interfaces
{
    public interface IBlogCommentService
    {
        CommentCreateResult Create(string text, int postId, int userId);
        bool Delete(int commentId, int userId);

    }
}
