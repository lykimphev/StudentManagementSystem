using AutoMapper;
using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;
using StudentManagement_System.Models;
using StudentManagement_System.Repository.Interface;
using StudentManagement_System.Service.Interface;

namespace StudentManagement_System.Service
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _environment;
        private const string PhotoFolder = "/uploads/students/";
        private const long MaxPhotoSize = 5 * 1024 * 1024; // 5MB

        public StudentService(IStudentRepository studentRepository, IMapper mapper, IWebHostEnvironment environment)
        {
            _studentRepository = studentRepository;
            _mapper = mapper;
            _environment = environment;
        }

        public async Task<List<StudentResDto>> GetAllStudent()
        {
            var data = await _studentRepository.GetAllStudent();
            return _mapper.Map<List<StudentResDto>>(data);
        }

        public async Task<StudentResDto> GetStudentById(int id)
        {
            var data = await _studentRepository.GetStudentById(id);
            if (data == null)
            {
                throw new Exception("Student not found!");
            }
            return _mapper.Map<StudentResDto>(data);
        }

        public async Task<StudentResDto> SaveChangeStudent(StudentReqDto studentRequest)
        {
            if (studentRequest == null)
            {
                throw new Exception("Student can't be null");
            }

            if (await _studentRepository.IsCodeUsed(studentRequest.StudentCode!, studentRequest.ID))
            {
                throw new InvalidOperationException("Student code already exists.");
            }

            Student student;
            if (studentRequest.ID == 0)
            {
                student = _mapper.Map<Student>(studentRequest);
            }
            else
            {
                var data = await _studentRepository.GetStudentById(studentRequest.ID);
                if (data == null)
                {
                    throw new InvalidOperationException("Student not found.");
                }
                _mapper.Map(studentRequest, data);
                student = data;
            }

            var oldPhoto = student.Photo;
            if (studentRequest.Photo != null)
            {
                student.Photo = await SavePhoto(studentRequest.Photo);
            }
            else if (studentRequest.RemovePhoto)
            {
                student.Photo = null;
            }

            if (studentRequest.ID == 0)
            {
                student = await _studentRepository.CreateStudent(student);
            }
            else
            {
                student = await _studentRepository.UpdateStudent(student);
            }

            // delete the old file only after the database is saved
            if (oldPhoto != student.Photo)
            {
                DeletePhoto(oldPhoto);
            }

            return _mapper.Map<StudentResDto>(student);
        }

        public async Task<StudentResDto> DeleteStudent(int id)
        {
            var data = await _studentRepository.GetStudentById(id);
            if (data == null)
            {
                throw new Exception("Student not found!");
            }

            await _studentRepository.DeleteStudent(data);
            DeletePhoto(data.Photo);
            return _mapper.Map<StudentResDto>(data);
        }

        private async Task<string> SavePhoto(IFormFile file)
        {
            if (file.Length == 0 || file.Length > MaxPhotoSize)
                throw new InvalidOperationException("Photo must be smaller than 5MB.");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (extension is not (".jpg" or ".jpeg" or ".png"))
                throw new InvalidOperationException("Photo must be a .jpg or .png file.");

            // check the first bytes, because a file can be renamed to .jpg
            var header = new byte[4];
            await using (var input = file.OpenReadStream())
            {
                await input.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false);
            }
            bool isJpg = header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
            bool isPng = header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47;
            if (!isJpg && !isPng)
                throw new InvalidOperationException("The file is not a real image.");

            var folder = Path.Combine(_environment.WebRootPath, "uploads", "students");
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid().ToString("N") + extension;
            await using (var output = File.Create(Path.Combine(folder, fileName)))
            {
                await file.CopyToAsync(output);
            }
            return PhotoFolder + fileName;
        }

        private void DeletePhoto(string? photo)
        {
            if (photo == null || !photo.StartsWith(PhotoFolder)) return;

            var path = Path.Combine(_environment.WebRootPath, "uploads", "students", Path.GetFileName(photo));
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
