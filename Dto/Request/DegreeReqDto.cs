using System.ComponentModel.DataAnnotations;

namespace StudentManagement_System.Dto.Request
{
    public class DegreeReqDto
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string? EnglishName { get; set; }
        [Required]
        [StringLength(100)]
        public string? KhmerName { get; set; }
    }
}
