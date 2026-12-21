using AutoMapper;
using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;
using StudentManagement_System.Models;
using StudentManagement_System.Repository.Interface;
using StudentManagement_System.Service.Interface;

namespace StudentManagement_System.Service
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IPromotionRepository _promotionRepository;
        private readonly IGradeRepository _gradeRepository;
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly IMapper _mapper;
        public EnrollmentService(IStudentRepository studentRepository, IPromotionRepository promotionRepository, IGradeRepository gradeRepository, IEnrollmentRepository enrollmentRepository, IMapper mapper)
        {
            _studentRepository = studentRepository;
            _promotionRepository = promotionRepository;
            _gradeRepository = gradeRepository;
            _enrollmentRepository = enrollmentRepository;
            _mapper = mapper;
        }

        public async Task<List<EnrollmentResDto>> GetAllEnrollments()
        {
            var data = await _enrollmentRepository.GetAllEnrollment();
            return _mapper.Map<List<EnrollmentResDto>>(data);
        }

        public async Task<EnrollmentResDto?> GetEnrollmentById(int id)
        {
            var data = await _enrollmentRepository.GetEnrollmentById(id);
            if(data == null)
            {
                throw new Exception("Enrollment not found!!!");
            }
            return _mapper.Map<EnrollmentResDto>(data);
        }

        public async Task<EnrollmentResDto> SaveChangeEnrollment(EnrollmentReqDto req)
        {
            if (req == null)
            {
                throw new Exception("Enrollment can't be empty");
            }

            if (await _studentRepository.GetStudentById(req.StudentId) == null)
            {
                throw new InvalidOperationException("Student not found!");
            }

            if (await _gradeRepository.GetGradeById(req.GradeId) == null)
            {
                throw new InvalidOperationException("Grade not found!");
            }

            if (await _promotionRepository.GetPromotionById(req.PromotionId) == null)
            {
                throw new InvalidOperationException("Promotion not found!");
            }

            Enrollment enrollment;
            if (req.Id == 0)
            {
                enrollment = _mapper.Map<Enrollment>(req);
                enrollment = await _enrollmentRepository.CreateEnrollment(enrollment);
            }
            else
            {
                var data = await _enrollmentRepository.GetEnrollmentById(req.Id);
                if (data == null)
                {
                    throw new Exception("Enrollment not found!");
                }

                _mapper.Map(req, data);
                await _enrollmentRepository.UpdateEnrollment(data);
                enrollment = data;
            }

            return _mapper.Map<EnrollmentResDto>(enrollment);
        }

        public async Task<EnrollmentResDto> DeleteEnrollment(int id)
        {
            var data = await _enrollmentRepository.GetEnrollmentById(id);
            if (data == null)
            {
                throw new Exception("ID not found!!");
            }

            await _enrollmentRepository.DeleteEnrollment(data);
            return _mapper.Map<EnrollmentResDto>(data);
        }
    }
}
