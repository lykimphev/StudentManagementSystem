using System.ComponentModel.DataAnnotations;

namespace StudentManagement_System.Dto.Request
{
    public class StudentReqDto
    {
        public int ID { get; set; }
        [Required]
        [StringLength(20)]
        public string? StudentCode { get; set; }
        [Required]
        [StringLength(50)]
        public string? EnglishName { get; set; }
        [Required]
        [StringLength(50)]
        public string? KhmerName { get; set; }
        [Required]
        [RegularExpression("Male|Female")]
        public string? Gender { get; set; }
        [Required]
        public DateOnly? DOB { get; set; }
        [StringLength(20)]
        public string? Phone { get; set; }
        [StringLength(100)]
        public string? POB { get; set; }
        [StringLength(50)]
        public string? Major { get; set; }
        public IFormFile? Photo { get; set; }
        public bool RemovePhoto { get; set; }
    }
}
