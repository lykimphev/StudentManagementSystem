namespace StudentManagement_System.Dto.Response
{
    public class RoomResDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int BuildingId { get; set; }
        public BuildingResDto? Building { get; set; }
    }
}
