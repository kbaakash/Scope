namespace Scope.Repositories.School
{
    public interface ISchoolRepository
    {
        Task<bool>SchoolCodeExistsAsync(string code);
        void AddSchool(Models.School school);
    }
}
