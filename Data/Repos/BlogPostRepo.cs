using Microsoft.EntityFrameworkCore;
using WebAPIBlog.Data.Entities;
using WebAPIBlog.Data.Interfaces;

namespace WebAPIBlog.Data.Repos
{
    public class BlogPostRepo : IBlogPostRepo
    {
        private readonly BlogDb _context;

        public BlogPostRepo(BlogDb context)
        {
            _context = context;
        }

        public void Create(BlogPost post)
        {
            _context.blogPosts.Add(post);
            _context.SaveChanges();
        }

        public void Delete(BlogPost post)
        {
            _context.blogPosts.Remove(post);
            _context.SaveChanges();
        }

        public List<BlogPost> GetAll()
        {
            return _context.blogPosts
                .Include(p => p.User)
                .Include(p => p.Category)
                .ToList();
        }

        public BlogPost GetById(int id)
        {
            var post = _context.blogPosts
                .Include(p => p.User)
                .Include(p => p.Category)
                .FirstOrDefault(p => p.BlogPostId == id);

            return post;
        }

        public void Update(BlogPost post)
        {
            _context.blogPosts.Update(post);
            _context.SaveChanges();
        }

        public List<BlogPost> Search(int? categoryId, string? title)
        {
            var query = _context.blogPosts
                .Include(p => p.Category)
                .Include(p => p.User)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(title))
                query = query.Where(p => p.Title.Contains(title));

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            return query.ToList();
        }
    }
}
