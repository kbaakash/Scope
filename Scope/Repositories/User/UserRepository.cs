using Microsoft.EntityFrameworkCore;
using Scope.Data;

namespace Scope.Repositories.User
{
    public class UserRepository:IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
           _context = context; 
        }
        public void AddUser(Models.User user)
        {
            _context.Users.Add(user);
        }
        public async Task<Models.User> GetByUsername(string userName, string schoolCode)
        {
            return await _context.Users
                .Where(u=>u.Username==userName && u.School.Code==schoolCode)
                .FirstOrDefaultAsync();
        }

    }
}
