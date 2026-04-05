using Scope.DTOs.Admin;
namespace Scope.Services
{
    public interface ISchoolService
    {
        Task<string> CreateSchoolAsync(CreateSchoolDto dto);
    }
}
