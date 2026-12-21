using StudentManagement_System.Models;

namespace StudentManagement_System.Repository.Interface
{
    public interface IBuildingRepository
    {
        Task<List<Building>> GetAllBuilding();
        Task<Building?> GetBuildingById(int id);
        Task<Building> CreateBuilding(Building building);
        Task<Building> UpdateBuilding(Building building);
        Task<Building> DeleteBuilding(Building building);
    }
}
