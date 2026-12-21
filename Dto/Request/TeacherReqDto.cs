using System.ComponentModel.DataAnnotations;

namespace StudentManagement_System.Dto.Request
{
    public class TeacherReqDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string? EnglishName { get; set; }

        [Required]
        [StringLength(50)]
        public string? KhmerName { get; set; }
    }
}
