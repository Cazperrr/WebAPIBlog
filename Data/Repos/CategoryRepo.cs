using WebAPIBlog.Data.Entities;
using WebAPIBlog.Data.Interfaces;

namespace WebAPIBlog.Data.Repos
{
    public class CategoryRepo : ICategoryRepo
    {
        private readonly BlogDb _context;

        public CategoryRepo(BlogDb context)
        {
            _context = context;
        }

        public List<BlogCategory> GetCategories()
        {
            var categories = _context.blogCategories.ToList();

            return categories;
        }
    }
}
