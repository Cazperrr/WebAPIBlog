using WebAPIBlog.Core.Services.Interfaces;
using WebAPIBlog.Data.Entities;
using WebAPIBlog.Data.Interfaces;

namespace WebAPIBlog.Core.Services
{
    public class BlogPostService : IBlogPostService
    {
        private readonly IBlogPostRepo _repo;
        private readonly IAuthService _service;

        public BlogPostService(IBlogPostRepo repo, IAuthService service)
        {
            _repo = repo;
            _service = service;
        }

        public bool Create(BlogPost post, int userId)
        {
            var user = _service.GetUser(userId);

            if (user == null)
                return false;

            post.UserId = userId;
            _repo.Create(post);
            return true;
        }

        public bool Delete(BlogPost post, int userId)
        {
            var user = _service.GetUser(userId);

            if (user == null)
                return false;

            if (post.UserId == userId)
            {
                _repo.Delete(post);
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool Update(BlogPost post, int userId)
        {
            var user = _service.GetUser(userId);

            if (user == null)
                return false;

            if (post.UserId == userId)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
