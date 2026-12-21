using System.ComponentModel.DataAnnotations;

namespace StudentManagement_System.Dto.Request
{
    public class SubjectGroupReqDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string? Name { get; set; }
    }
}
