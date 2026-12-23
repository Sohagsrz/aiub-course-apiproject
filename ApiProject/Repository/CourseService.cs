using ApiProject.Data;
using ApiProject.DTO.Course;
using ApiProject.Model;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace ApiProject.Repository
{
    public class CourseService : ICourseService
    {
        private readonly AppDbContext _dbContext;
        private readonly IMapper _mapper;

        public CourseService(AppDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public List<CourseDto> GetAll()
        {
            var courses = _dbContext.Courses
                .ToList();

            return _mapper.Map<List<CourseDto>>(courses);
        }

        public CourseDto? GetById(int id)
        {
            var course = _dbContext.Courses
                .FirstOrDefault(course => course.Id == id);
            if(course == null)
            {
                return null;
            }
            var data= _mapper.Map<CourseDto>(course);

            return data;
        }

        public CourseDto Create(CourseCreateDto request)
        {
            var course = _mapper.Map<Course>(request);
            _dbContext.Courses.Add(course);
            _dbContext.SaveChanges();

            var data= _mapper.Map<CourseDto>(course);
            return data;
        }

        public CourseDto? Update(int id, CourseUpdateDto request)
        {
            var course = _dbContext.Courses.Find(id);
            if (course == null)
            {
                return null;
            }

            _mapper.Map(request, course);
            _dbContext.SaveChanges();

            var data = _mapper.Map<CourseDto>(course);
            return data;
        }

        public bool Delete(int id)
        {
            var course = _dbContext.Courses.Find(id);
            if (course == null)
            {
                return false;
            }

            _dbContext.Courses.Remove(course);
            _dbContext.SaveChanges();
            return true;
        }
    }
}
