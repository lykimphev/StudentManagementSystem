using AutoMapper;
using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;
using StudentManagement_System.Models;
using StudentManagement_System.Repository.Interface;
using StudentManagement_System.Service.Interface;

namespace StudentManagement_System.Service
{
    public class RoomService : IRoomService
    {
        private readonly IMapper _mapper;
        private readonly IRoomRepository _roomRepository;
        private readonly IBuildingRepository _buildingRepository;
        public RoomService(IMapper mapper, IRoomRepository roomRepository, IBuildingRepository buildingRepository)
        {
            _mapper = mapper;
            _roomRepository = roomRepository;
            _buildingRepository = buildingRepository;
        }

        public async Task<List<RoomResDto>> GetAllRoom()
        {
            var data = await _roomRepository.GetAllRoom();
            return _mapper.Map<List<RoomResDto>>(data);
        }

        public async Task<RoomResDto?> GetRoomById(int id)
        {
            var data = await _roomRepository.GetRoomById(id);
            if (data == null)
            {
                throw new Exception("Room not found!!!");
            }
            return _mapper.Map<RoomResDto?>(data);
        }

        public async Task<RoomResDto> SaveChangeRoom(RoomReqDto req)
        {
            if (await _buildingRepository.GetBuildingById(req.BuildingId) == null)
            {
                throw new InvalidOperationException("Building not found!!!");
            }
            Room room;
            if(req.Id == 0)
            {
                room = _mapper.Map<Room>(req);
                room = await _roomRepository.CreateRoom(room);
            }
            else
            {
                var data = await _roomRepository.GetRoomById(req.Id);
                if(data == null)
                {
                    throw new Exception("Room not found!!!");
                }
                _mapper.Map(req, data);
                await _roomRepository.UpdateRoom(data);
                room = data;
            }
            return _mapper.Map<RoomResDto>(room);
        }

        public async Task<RoomResDto> DeleteRoom(int id)
        {
            var data = await _roomRepository.GetRoomById(id);
            if (data == null)
            {
                throw new Exception("Room not found!!!");
            }
            await _roomRepository.DeleteRoom(data);
            return _mapper.Map<RoomResDto>(data);
        }
    }
}
