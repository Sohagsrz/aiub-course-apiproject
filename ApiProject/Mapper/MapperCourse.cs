using ApiProject.DTO.Course;
using ApiProject.Model;
using AutoMapper;

namespace ApiProject.Mapper
{
    public class MapperCourse: Profile

    {

        public MapperCourse()
        {
            CreateMap<Course,CourseDto>();
            CreateMap<CourseCreateDto, Course>();
            CreateMap<CourseUpdateDto, Course>();
        }
    }
}
