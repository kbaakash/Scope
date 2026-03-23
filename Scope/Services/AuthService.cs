using Microsoft.AspNetCore.Identity;
using Scope.Data;
using Scope.DTOs.Auth;
using Scope.Models;
using Scope.Repositories.School;
using Scope.Repositories.User;

namespace Scope.Services
{
    public class AuthService : IAuthService
    {
        private readonly ISchoolRepository _schoolRepository;
        private readonly IUserRepository _userRepository;
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IJwtService _jwtService;
        public AuthService(ISchoolRepository schoolRepository, AppDbContext context, IUserRepository userRepository,IPasswordHasher<User> passwordHasher, IJwtService jwtService)
        {
           _schoolRepository = schoolRepository;
           _context = context;
           _userRepository= userRepository;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
        }
        public async Task<LoginResponseDto> Login(LoginRequestDto dto)
        {
            //validate school
            if(!await _schoolRepository.SchoolCodeExistsAsync(dto.SchoolCode))
               throw new UnauthorizedAccessException("Invalid school code or School is inactive");

            //validate user
            var user = await _userRepository.GetByUsername(dto.Username, dto.SchoolCode);
            if (user == null)
                throw new UnauthorizedAccessException("Invalid username");

            //verify password
            var verifyPass = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            if (verifyPass == PasswordVerificationResult.Failed)
                throw new UnauthorizedAccessException("Wrong Password");
            var token = _jwtService.GenerateJwtToken(user);
            return new LoginResponseDto{
                Token= token,
                Role=user.Role
            };
        }
    }
}
