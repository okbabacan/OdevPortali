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
                .ForMember(d => d.HomeworkCount, o => o.MapFrom(s => s.Homeworks.Count));

            CreateMap<Homework, HomeworkModel>()
                .ForMember(d => d.CourseName, o => o.MapFrom(s => s.Course.Name))
                .ForMember(d => d.AssignmentCount, o => o.MapFrom(s => s.Assignments.Count));
        }
    }
}
