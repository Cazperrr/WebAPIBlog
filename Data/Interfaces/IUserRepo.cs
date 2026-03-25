using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using WebAPIBlog.Data.Entities;

namespace WebAPIBlog.Data.Interfaces
{
    public interface IUserRepo
    {
        void UpdateUser(User user);

        void RemoveUser(User user);

        User GetByUsername(string username);

        User GetById(int userId);
        void CreateUser(User user);
    }
}
