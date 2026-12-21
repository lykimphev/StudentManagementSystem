using StudentManagement_System.Data;
using StudentManagement_System.Repository.Interface;
using StudentManagement_System.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentManagement_System.Repository
{
    public class RoomRepository : IRoomRepository
    {
        private readonly ApplicationDbContext _context;
        public RoomRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Room>> GetAllRoom()
        {
            var data = await _context.TblRoom
                .Include(b => b.Building)
                .OrderBy(r => r.Id)
                .ToListAsync();
            return data;
        }

        public async Task<Room?> GetRoomById(int id)
        {
            var data = await _context.TblRoom.FirstOrDefaultAsync(r => r.Id == id);
            return data;
        }

        public async Task<Room> CreateRoom(Room room)
        {
            await _context.TblRoom.AddAsync(room);
            await _context.SaveChangesAsync();
            return room;
        }

        public async Task<Room> UpdateRoom(Room room)
        {
            _context.TblRoom.Update(room);
            await _context.SaveChangesAsync();
            return room;
        }

        public async Task<Room> DeleteRoom(Room room)
        {
            _context.TblRoom.Remove(room);
            await _context.SaveChangesAsync();
            return room;
        }
    }
}
