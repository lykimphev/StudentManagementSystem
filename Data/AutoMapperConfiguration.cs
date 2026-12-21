using AutoMapper;
using StudentManagement_System.Dto.Request;
using StudentManagement_System.Dto.Response;
using StudentManagement_System.Models;

namespace StudentManagement_System.Data
{
    public class AutoMapperConfiguration : Profile
    {
        public AutoMapperConfiguration()
        {
            // Degree
            CreateMap<DegreeReqDto, Degree>().ReverseMap();
            CreateMap<DegreeResDto, Degree>().ReverseMap();

            // Grade
            CreateMap<GradeReqDto, Grade>()
                .ForMember(x => x.Degree, opt => opt.Ignore());
            CreateMap<Grade, GradeResDto>().ReverseMap();

            // Student
            CreateMap<StudentReqDto, Student>()
                .ForMember(x => x.Photo, opt => opt.Ignore());
            CreateMap<StudentResDto, Student>().ReverseMap();

            // Promotion
            CreateMap<PromotionReqDto, Promotion>()
                .ForMember(x => x.Degree, opt => opt.Ignore());
            CreateMap<Promotion, PromotionResDto>().ReverseMap();

            //Year
            CreateMap<YearReqDto, Year>()
                .ForMember(x => x.Promotion, opt => opt.Ignore())
                .ForMember(g => g.Grade, opt => opt.Ignore());
            CreateMap<Year, YearResDto>().ReverseMap();

            //Semester
            CreateMap<SemesterReqDto, Semester>()
                .ForMember(s => s.Year, opt => opt.Ignore());
            CreateMap<Semester, SemesterResDto>().ReverseMap();

            //Enrollment
            CreateMap<EnrollmentReqDto, Enrollment>()
                .ForMember(g => g.Grade, opt => opt.Ignore())
                .ForMember(s => s.Student, opt => opt.Ignore())
                .ForMember(p => p.Promotion, opt => opt.Ignore());
            CreateMap<Enrollment, EnrollmentResDto>().ReverseMap();

            //Teacher
            CreateMap<TeacherReqDto, Teacher>().ReverseMap();
            CreateMap<Teacher, TeacherResDto>().ReverseMap();

            //StudyTime
            CreateMap<StudyTimeReqDto, StudyTime>().ReverseMap();
            CreateMap<StudyTime,StudyTimeResDto>().ReverseMap();

            //Building
            CreateMap<BuildingReqDto, Building>().ReverseMap();
            CreateMap<Building, BuildingResDto>().ReverseMap();

            //Room
            CreateMap<RoomReqDto, Room>()
                .ForMember(b => b.Building, opt => opt.Ignore());
            CreateMap<Room, RoomResDto>().ReverseMap();

            //Group
            CreateMap<GroupReqDto, Group>()
                .ForMember(g => g.Semester, opt => opt.Ignore())
                .ForMember(g => g.Teacher, opt => opt.Ignore())
                .ForMember(g => g.StudyTime, opt => opt.Ignore())
                .ForMember(g => g.Room, opt => opt.Ignore());
            CreateMap<Group, GroupResDto>().ReverseMap();

            //StudentGroup
            CreateMap<StudentGroupReqDto, StudentGroup>()
                .ForMember(sg => sg.Group, opt => opt.Ignore())
                .ForMember(sg => sg.Student, opt => opt.Ignore());
            CreateMap<StudentGroup, StudentGroupResDto>().ReverseMap();

            //SubjectGroup
            CreateMap<SubjectGroupReqDto, SubjectGroup>().ReverseMap();
            CreateMap<SubjectGroup, SubjectGroupResDto>().ReverseMap();

            //Subject
            CreateMap<SubjectReqDto, Subject>()
                .ForMember(s => s.SubjectGroup, opt => opt.Ignore());
            CreateMap<Subject, SubjectResDto>().ReverseMap();

            //Score
            CreateMap<ScoreReqDto, Score>()
                .ForMember(sc => sc.Semester, opt => opt.Ignore())
                .ForMember(sc => sc.StudentGroup, opt => opt.Ignore())
                .ForMember(sc => sc.Subject, opt => opt.Ignore());
            CreateMap<Score, ScoreResDto>().ReverseMap();
        }
    }
}
