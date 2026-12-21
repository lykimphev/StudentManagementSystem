using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;

namespace StudentManagement_System.Service.Interface
{
    public interface IGroupService
    {
        Task<List<GroupResDto>> GetAllGroup();
        Task<GroupResDto> GetGroupById(int id);
        Task<GroupResDto> SaveChangeGroup(GroupReqDto req);
        Task<bool> DeleteGroup(int id);
    }
}
