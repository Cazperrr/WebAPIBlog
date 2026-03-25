using WebAPIBlog.Core.Enum;
using WebAPIBlog.Core.Services.Interfaces;
using WebAPIBlog.Data.Entities;
using WebAPIBlog.Data.Interfaces;

namespace WebAPIBlog.Core.Services
{
    public class BlogCommentService : IBlogCommentService
    {
        private readonly IBlogCommentRepo _repo;
        private readonly IAuthService _service;
        private readonly IBlogPostRepo _blogRepo;

        public BlogCommentService(IBlogCommentRepo repo, IAuthService service, IBlogPostRepo blogRepo)
        {
            _repo = repo;
            _service = service;
            _blogRepo = blogRepo;
        }

        public CommentCreateResult Create(string text, int postId, int userId)
        {
            var user = _service.GetUser(userId);
            if (user == null)
                return CommentCreateResult.NotLoggedIn;

            var post = _blogRepo.GetById(postId);
            if (post == null)
                return CommentCreateResult.PostNotFound;

            if (post.UserId == userId)
                return CommentCreateResult.CannotCommentOwnPost;

            var comment = new BlogComment
            {
                Text = text,
                BlogPostId = postId,
                UserId = userId
            };

            _repo.CreateComment(comment);
            return CommentCreateResult.Success;
        }

        public bool Delete(int commentId, int userId)
        {
            var comment = _repo.GetById(commentId);
            if (comment == null)
                return false;

            if (comment.UserId != userId)
                return false;

            _repo.Delete(comment);
            return true;
        }

    }
}
