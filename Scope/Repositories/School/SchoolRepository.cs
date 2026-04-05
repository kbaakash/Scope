
using Microsoft.EntityFrameworkCore;
using Scope.Data;
namespace Scope.Repositories.School
{
    public class SchoolRepository : ISchoolRepository
    {
        private readonly AppDbContext _context;
        public SchoolRepository(AppDbContext context)
        {
            _context = context;
        }
        public void AddSchool(Models.School school)
        {
           _context.Schools.Add(school);
        }

        public async Task<bool> SchoolCodeExistsAsync(string code)
        {
            return await _context.Schools.AnyAsync(s=>s.Code == code && s.Status);  
        }
    }
}
