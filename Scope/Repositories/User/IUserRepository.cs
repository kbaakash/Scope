using Scope.Models;

namespace Scope.Repositories.User
{
    public interface IUserRepository
    {
        void AddUser(Models.User user);
        Task <Models.User> GetByUsername(string userName, string schoolCode);
    }
}
