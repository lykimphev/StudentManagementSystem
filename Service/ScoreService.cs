using AutoMapper;
using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;
using StudentManagement_System.Models;
using StudentManagement_System.Repository.Interface;
using StudentManagement_System.Service.Interface;

namespace StudentManagement_System.Service
{
    public class ScoreService : IScoreService
    {
        private readonly IScoreRepository _scoreRepository;
        private readonly ISemesterRepository _semesterRepository;
        private readonly IStudentGroupRepository _studentGroupRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly IMapper _mapper;

        public ScoreService(
            IScoreRepository scoreRepository,
            ISemesterRepository semesterRepository,
            IStudentGroupRepository studentGroupRepository,
            ISubjectRepository subjectRepository,
            IMapper mapper)
        {
            _scoreRepository = scoreRepository;
            _semesterRepository = semesterRepository;
            _studentGroupRepository = studentGroupRepository;
            _subjectRepository = subjectRepository;
            _mapper = mapper;
        }

        public async Task<List<ScoreResDto>> GetAllScore()
        {
            var data = await _scoreRepository.GetAllScore();
            return _mapper.Map<List<ScoreResDto>>(data);
        }

        public async Task<ScoreResDto> GetScoreById(int id)
        {
            var data = await _scoreRepository.GetScoreById(id);
            if (data == null)
            {
                throw new Exception("Score not found!");
            }
            return _mapper.Map<ScoreResDto>(data);
        }

        public async Task<ScoreResDto> SaveChangeScore(ScoreReqDto req)
        {
            if (req == null)
            {
                throw new ArgumentNullException(nameof(req), "Score request cannot be null");
            }

            if (await _semesterRepository.GetSemesterById(req.SemesterId) == null)
                throw new InvalidOperationException($"Semester with ID {req.SemesterId} not found!");

            if (await _studentGroupRepository.GetStudentGroupById(req.StudentGroupId) == null)
                throw new InvalidOperationException($"StudentGroup with ID {req.StudentGroupId} not found!");

            if (await _subjectRepository.GetSubjectById(req.SubjectId) == null)
                throw new InvalidOperationException($"Subject with ID {req.SubjectId} not found!");

            Score score;
            if (req.Id == 0)
            {
                score = _mapper.Map<Score>(req);
                score = await _scoreRepository.CreateScore(score);
            }
            else
            {
                var existing = await _scoreRepository.GetScoreById(req.Id);
                if (existing == null)
                {
                    throw new InvalidOperationException($"Score with ID {req.Id} not found!");
                }
                _mapper.Map(req, existing);
                score = await _scoreRepository.UpdateScore(existing);
            }

            return _mapper.Map<ScoreResDto>(score);
        }

        public async Task<bool> DeleteScore(int id)
        {
            var data = await _scoreRepository.GetScoreById(id);
            if (data == null)
            {
                throw new Exception("Score not found!");
            }
            data.Semester = null;
            data.StudentGroup = null;
            data.Subject = null;
            return await _scoreRepository.DeleteScore(data);
        }
    }
}
