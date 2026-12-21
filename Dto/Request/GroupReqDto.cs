using System.ComponentModel.DataAnnotations;

namespace StudentManagement_System.Dto.Request
{
    public class GroupReqDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string? Name { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid semester.")]
        public int SemesterId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid teacher.")]
        public int TeacherId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid study time.")]
        public int StudyTimeId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid room.")]
        public int RoomId { get; set; }
    }
}
