using Microsoft.AspNetCore.Mvc;
using StudentService.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace StudentService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private readonly StudentDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public EnrollmentsController(StudentDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> GetEnrollments() => Ok(await _context.Enrollments.ToListAsync());

        [HttpPost]
        public async Task<IActionResult> EnrollStudent([FromBody] Enrollment enrollment)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("CourseService");
                var response = await client.GetAsync($"api/courses/{enrollment.CourseId}");

                if (!response.IsSuccessStatusCode)
                    return BadRequest("Invalid course ID.");

                var json = await response.Content.ReadAsStringAsync();
                var course = JsonSerializer.Deserialize<CourseDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                enrollment.CourseTitle = course.Title;

                _context.Enrollments.Add(enrollment);
                await _context.SaveChangesAsync();

                return Ok(enrollment);
            }
            catch (HttpRequestException ex)
            {
                // upstream service / network / TLS problem
                return StatusCode(StatusCodes.Status503ServiceUnavailable, $"Course service unavailable: {ex.Message}");
            }
        }

        private class CourseDto
        {
            public string Title { get; set; }
        }
    }
}

