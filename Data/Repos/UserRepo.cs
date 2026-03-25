using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using WebAPIBlog.Data.Entities;
using WebAPIBlog.Data.Interfaces;

namespace WebAPIBlog.Data.Repos
{
    public class UserRepo : IUserRepo
    {
        private readonly BlogDb _context;

        public UserRepo(BlogDb context)
        {
            _context = context;
        }

        public void CreateUser(User user)
        {
            _context.users.Add(user);
            _context.SaveChanges();
        }

        public User GetById(int userId)
        {
            var user = _context.users
                .FirstOrDefault(u => u.UserId == userId);

            return user;
        }

        public User GetByUsername(string username)
        {
            var user = _context.users
                .Where(u => u.UserName.Contains(username))
                .FirstOrDefault();

            return user;
        }

        public void RemoveUser(User user)
        {
            _context.users.Remove(user);
            _context.SaveChanges();
        }

        public void UpdateUser(User user)
        {
            _context.users.Update(user);
            _context.SaveChanges();
        }
    }
}
