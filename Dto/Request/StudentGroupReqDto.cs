using System.ComponentModel.DataAnnotations;

namespace StudentManagement_System.Dto.Request
{
    public class StudentGroupReqDto
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid group.")]
        public int GroupId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid student.")]
        public int StudentId { get; set; }
    }
}
