using AutoMapper;
using OdevPortali.Models;
using OdevPortali.ViewModels;

namespace OdevPortali.Mapping
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<User, UserModel>().ReverseMap();

            CreateMap<Course, CourseModel>()
                .ForMember(d => d.HomeworkCount, o => o.MapFrom(s => s.Homeworks.Count))
                .ForMember(d => d.TeacherName, o => o.MapFrom(s => s.Teacher != null ? s.Teacher.FullName : null));

            CreateMap<Homework, HomeworkModel>()
                .ForMember(d => d.CourseName, o => o.MapFrom(s => s.Course.Name))
                .ForMember(d => d.AssignmentCount, o => o.MapFrom(s => s.Assignments.Count));
        }
    }
}
