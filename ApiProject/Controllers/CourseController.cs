using ApiProject.DTO.Course;
using ApiProject.Repository;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ApiProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;

        private readonly IMapper _mapper;
        public CourseController(ICourseService courseService, IMapper mapper)
        {
            _courseService = courseService;
            _mapper = mapper;
        }

        [HttpGet]
        public ActionResult<List<CourseDto>> GetAll()
        {
            var data = _courseService.GetAll();
            return Ok(data);
        }

        [HttpGet("{id:int}")]
        public ActionResult<CourseDto> GetById(int id)
        {
            var course = _courseService.GetById(id);
            if(course == null)
            {
                return NotFound();
            }
            return  Ok(course);
        }

        [HttpPost]
        public ActionResult<CourseDto> Create(CourseCreateDto request)
        {
            var course = _courseService.Create(request);
            return Ok(course);
        }

        [HttpPut("{id:int}")]
        public ActionResult<CourseDto> Update(int id, CourseUpdateDto request)
        {
            var course = _courseService.Update(id, request);
            if (course == null)
            {
                return NotFound();
            }

            return Ok(course);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var deleted = _courseService.Delete(id);
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
