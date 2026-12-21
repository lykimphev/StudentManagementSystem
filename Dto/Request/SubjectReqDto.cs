using System.ComponentModel.DataAnnotations;

namespace StudentManagement_System.Dto.Request
{
    public class SubjectReqDto
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid subject group.")]
        public int SubjectGroupId { get; set; }

        [Required]
        [StringLength(50)]
        public string? Name { get; set; }
    }
}
