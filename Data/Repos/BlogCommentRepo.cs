using WebAPIBlog.Data.Entities;
using WebAPIBlog.Data.Interfaces;

namespace WebAPIBlog.Data.Repos
{
    public class BlogCommentRepo : IBlogCommentRepo
    {
        private readonly BlogDb _context;

        public BlogCommentRepo(BlogDb context)
        {
            _context = context;
        }

        public void CreateComment(BlogComment comment)
        {
            _context.blogComments.Add(comment);
            _context.SaveChanges();
        }

        public void Delete(BlogComment comment)
        {
            _context.blogComments.Remove(comment);
            _context.SaveChanges();
        }

        public BlogComment? GetById(int id)
        {
            var comment = _context.blogComments
                .FirstOrDefault(c => c.BlogCommentId == id);

            return comment;
        }

        public List<BlogComment> GetByPostId(int postId)
        {
            var comments = _context.blogComments
                .Where(c => c.BlogPostId == postId)
                .ToList();

            return comments;
        }
    }
}
