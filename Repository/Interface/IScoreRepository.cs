using StudentManagement_System.Models;

namespace StudentManagement_System.Repository.Interface
{
    public interface IScoreRepository
    {
        Task<List<Score>> GetAllScore();
        Task<Score?> GetScoreById(int id);
        Task<Score> CreateScore(Score score);
        Task<Score> UpdateScore(Score score);
        Task<bool> DeleteScore(Score score);
    }
}
