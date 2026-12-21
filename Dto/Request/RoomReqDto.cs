using System.ComponentModel.DataAnnotations;

namespace StudentManagement_System.Dto.Request
{
    public class RoomReqDto
    {
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string? Name { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int BuildingId { get; set; }
    }
}
