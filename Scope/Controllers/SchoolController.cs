using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Scope.DTOs.Admin;
using Scope.Services;

namespace Scope.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolController : ControllerBase
    {
        private readonly ISchoolService _service;
        public SchoolController(ISchoolService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> CreateSchool(CreateSchoolDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                var result = await _service.CreateSchoolAsync(dto);
                return Ok(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
