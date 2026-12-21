using StudentManagement_System.Service.Interface;
using StudentManagement_System.Repository.Interface;
using StudentManagement_System.Dto.Response;
using StudentManagement_System.Dto.Request;
using StudentManagement_System.Models;
using AutoMapper;

namespace StudentManagement_System.Service
{
    public class BuildingService : IBuildingService 
    {
        private readonly IMapper _mapper;
        private readonly IBuildingRepository _buildingRepository;
        public BuildingService(IMapper mapper, IBuildingRepository buildingRepository)
        {
            _mapper = mapper;
            _buildingRepository = buildingRepository;
        }

        public async Task<List<BuildingResDto>> GetAllBuilding()
        {
            var data = await _buildingRepository.GetAllBuilding();
            return _mapper.Map<List<BuildingResDto>>(data);
        }
        public async Task<BuildingResDto?> GetBuildingById(int id)
        {
            var data = await _buildingRepository.GetBuildingById(id);
            if (data == null)
            {
                throw new Exception("Building not found!!!");
            }
            return _mapper.Map<BuildingResDto?>(data);
        }
        public async Task<BuildingResDto> SaveChangeBuilding(BuildingReqDto buildingReq)
        {
            if (buildingReq == null)
            {
                throw new Exception("Building can't be empty");
            }
            Building building;
            if (buildingReq.Id == 0)
            {
                building = _mapper.Map<Building>(buildingReq);
                building = await _buildingRepository.CreateBuilding(building);
            }
            else
            {
                var data = await _buildingRepository.GetBuildingById(buildingReq.Id);
                if (data == null)
                {
                    throw new Exception("Building not found!!!");
                }
                _mapper.Map(buildingReq, data);
                await _buildingRepository.UpdateBuilding(data);
                building = data;
            }
            return _mapper.Map<BuildingResDto>(building);
        }

        public async Task<BuildingResDto> DeleteBuilding(int id)
        {
            var data = await _buildingRepository.GetBuildingById(id);
            if (data == null)
            {
                throw new Exception("Building not found!!!");
            }
            await _buildingRepository.DeleteBuilding(data);
            return _mapper.Map<BuildingResDto>(data);
        }
    }
}
