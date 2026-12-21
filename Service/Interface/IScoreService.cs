using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;

namespace StudentManagement_System.Service.Interface
{
    public interface IScoreService
    {
        Task<List<ScoreResDto>> GetAllScore();
        Task<ScoreResDto> GetScoreById(int id);
        Task<ScoreResDto> SaveChangeScore(ScoreReqDto req);
        Task<bool> DeleteScore(int id);
    }
}
