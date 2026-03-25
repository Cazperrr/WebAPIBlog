namespace WebAPIBlog.Core.Services.Interfaces
{
    public interface IUserService
    {
        bool Update(int userId, string username, string email, string password, int requestingUserId);
        bool Delete(int userId, int requestingUserId);
    }
}
