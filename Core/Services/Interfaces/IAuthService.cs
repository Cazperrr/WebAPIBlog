using WebAPIBlog.Data.Entities;

namespace WebAPIBlog.Core.Services.Interfaces
{
    public interface IAuthService
    {
        User? Login(string username, string password);
        User? GetUser(int userId);
        User? Register(string userName, string email, string password);
    }
}
