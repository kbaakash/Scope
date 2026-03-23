using Microsoft.AspNetCore.Identity;
using Scope.Data;
using Scope.DTOs.Admin;
using Scope.Models;
using Scope.Repositories.School;
using Scope.Repositories.User;

namespace Scope.Services
{
    public class SchoolService : ISchoolService
    {
        private readonly AppDbContext _context;
        private readonly ISchoolRepository _schoolRepo;
        private readonly IUserRepository _userRepo;
        public readonly IPasswordHasher<User> _passwordHasher;

        public SchoolService(
            AppDbContext context,
            ISchoolRepository schoolRepo,
            IUserRepository userRepo,
            IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _schoolRepo = schoolRepo;
            _userRepo = userRepo;
            _passwordHasher = passwordHasher;
        }

        public async Task<string> CreateSchoolAsync(CreateSchoolDto dto)
        {
            // Check whether the school code already exists
            if (await _schoolRepo.SchoolCodeExistsAsync(dto.Code))
                throw new Exception("School code already exists");

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Createating the School
                var school = new School
                {
                    Name = dto.Name,
                    Code = dto.Code,
                    AcademicStartDate = DateTime.UtcNow,
                    AcademicEndDate = DateTime.UtcNow.AddMonths(10),
                    Status = true
                };

                _schoolRepo.AddSchool(school);
                await _context.SaveChangesAsync();

                // Createating the Admin in User table

                var admin = new User
                {
                    SchoolId = school.Id,
                    Username = dto.AdminUsername,
                    Role = "SchoolAdmin",
                    Name = dto.AdminName
                };
                admin.PasswordHash=_passwordHasher.HashPassword(admin,dto.AdminPassword);

                _userRepo.AddUser(admin);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return "School created successfully";
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
