using StudentManagement_System.Models;

namespace StudentManagement_System.Repository.Interface
{
    public interface IRoomRepository
    {
        Task<List<Room>> GetAllRoom();
        Task<Room?> GetRoomById(int id);
        Task<Room> CreateRoom(Room room);
        Task<Room> UpdateRoom(Room room);
        Task<Room> DeleteRoom(Room room);
    }
}
