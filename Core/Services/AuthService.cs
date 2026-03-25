using WebAPIBlog.Core.Services.Interfaces;
using WebAPIBlog.Data.Entities;
using WebAPIBlog.Data.Interfaces;

namespace WebAPIBlog.Core.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepo _repo;
        public AuthService(IUserRepo repo)
        {
            _repo = repo;
        }

        public User? GetUser(int userId)
        {
            return _repo.GetById(userId);
        }

        public User? Login(string username, string password)
        {
            var user = _repo.GetByUsername(username);

            if (user == null)
                return null;

            if (user.Password != password)
                return null;

            return user;
        }

        public User? Register(string userName, string email, string password)
        {
            var existing = _repo.GetByUsername(userName);
            if (existing != null)
                return null;

            var user = new User
            {
                UserName = userName,
                Email = email,
                Password = password
            };

            _repo.CreateUser(user);
            return user;
        }
    }
}
