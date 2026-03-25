using WebAPIBlog.Core.Services.Interfaces;
using WebAPIBlog.Data.Interfaces;

namespace WebAPIBlog.Core.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepo _repo;

        public UserService(IUserRepo repo)
        {
            _repo = repo;
        }

        public bool Delete(int userId, int requestingUserId)
        {
            if (userId != requestingUserId)
                return false;

            var user = _repo.GetById(userId);
            if (user == null)
                return false;

            _repo.RemoveUser(user);
            return true;
        }

        public bool Update(int userId, string username, string email, string password, int requestingUserId)
        {
            if (userId != requestingUserId)
                return false;

            var user = _repo.GetById(userId);
            if (user == null)
                return false;

            user.UserName = username;
            user.Email = email;
            user.Password = password;

            _repo.UpdateUser(user);
            return true;
        }
    }
}
