using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;

namespace StudentManagement_System.Service.Interface
{
    public interface IBuildingService
    {
        Task<List<BuildingResDto>> GetAllBuilding();
        Task<BuildingResDto?> GetBuildingById(int id);
        Task<BuildingResDto> SaveChangeBuilding(BuildingReqDto buildingReq);
        Task<BuildingResDto> DeleteBuilding(int id);
    }
}
