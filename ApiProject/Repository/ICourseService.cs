using ApiProject.DTO.Course;
using System.Collections.Generic;

namespace ApiProject.Repository
{
    public interface ICourseService
    {
        List<CourseDto> GetAll();
        CourseDto? GetById(int id);
        CourseDto Create(CourseCreateDto request);
        CourseDto? Update(int id, CourseUpdateDto request);
        bool Delete(int id);
    }
}
