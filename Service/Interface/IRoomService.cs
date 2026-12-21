using StudentManagement_System.Dto.Response;
using StudentManagement_System.Dto.Request;

namespace StudentManagement_System.Service.Interface
{
    public interface IRoomService
    {
        Task<List<RoomResDto>> GetAllRoom();
        Task<RoomResDto?> GetRoomById(int id);
        Task<RoomResDto> SaveChangeRoom(RoomReqDto roomReq);
        Task<RoomResDto> DeleteRoom(int id);
    }
}
