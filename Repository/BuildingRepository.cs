using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;
using StudentManagement_System.Models;
using StudentManagement_System.Repository.Interface;

namespace StudentManagement_System.Repository
{
    public class BuildingRepository : IBuildingRepository
    {
        private readonly ApplicationDbContext _context;
        public BuildingRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Building>> GetAllBuilding()
        {
            var data = await _context.TblBuilding.OrderBy(x => x.Id).ToListAsync();
            return data;
        }
        public async Task<Building?> GetBuildingById(int studyId)
        {
            var data = await _context.TblBuilding.FirstOrDefaultAsync(x => x.Id == studyId);
            return data;
        }
        public async Task<Building> CreateBuilding(Building building)
        {
            await _context.TblBuilding.AddAsync(building);
            await _context.SaveChangesAsync();
            return building;
        }
        public async Task<Building> UpdateBuilding(Building building)
        {
            _context.TblBuilding.Update(building);
            await _context.SaveChangesAsync();
            return building;
        }
        public async Task<Building> DeleteBuilding(Building building)
        {
            _context.TblBuilding.Remove(building);
            await _context.SaveChangesAsync();
            return building;
        }
    }
}
