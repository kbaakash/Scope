using System.ComponentModel.DataAnnotations;

namespace Scope.DTOs.Teacher
{
    public class MarkAttendanceDto
    {
        [Required]
        public List<StudentAttendanceDto> Students { get; set; }

        [Required]
        public DateTime Date { get; set; }
    }

    public class StudentAttendanceDto
    {
        public int StudentId { get; set; }
        public string Status { get; set; }
    }
}
