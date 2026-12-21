namespace StudentManagement_System.Dto.Response
{
    public class GroupResDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int SemesterId { get; set; }
        public SemesterResDto? Semester { get; set; }
        public int TeacherId { get; set; }
        public TeacherResDto? Teacher { get; set; }
        public int StudyTimeId { get; set; }
        public StudyTimeResDto? StudyTime { get; set; }
        public int RoomId { get; set; }
        public RoomResDto? Room { get; set; }
    }
}
