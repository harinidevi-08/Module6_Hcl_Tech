
using Microsoft.AspNetCore.Mvc;
using StudentDirectoryAPI.Models;

namespace StudentDirectoryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(ILogger<StudentsController> logger)
        {
            _logger = logger;
        }

        private static List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Arun", Department = "ECE", Age = 21, Email = "arun@gmail.com" },
            new Student { Id = 2, Name = "Priya", Department = "CSE", Age = 20, Email = "priya@gmail.com" },
            new Student { Id = 3, Name = "Karthik", Department = "IT", Age = 22, Email = "karthik@gmail.com" }
        };

        // GET: api/students
        [HttpGet]
        public IActionResult GetStudents()
        {
            _logger.LogInformation("Retrieved all students. Total count: {Count}", students.Count);

            return Ok(students);
        }

        // POST: api/students
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            student.Id = students.Count + 1;

            students.Add(student);

            _logger.LogInformation(
                "New student added. StudentId: {StudentId}, Name: {StudentName}",
                student.Id, student.Name);

            return Ok(student);
        }

        // GET: api/students/1
        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            try
            {
                var student = students.FirstOrDefault(s => s.Id == id);

                if (student == null)
                {
                    _logger.LogWarning("Student with ID {StudentId} was not found", id);

                    return NotFound("Student not found");
                }

                _logger.LogInformation("Successfully retrieved student with ID {StudentId}", id);

                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while retrieving student with ID {StudentId}", id);

                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        // PUT: api/students/1
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, Student updatedStudent)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                _logger.LogWarning("Cannot update. Student with ID {StudentId} was not found", id);

                return NotFound("Student not found");
            }

            student.Name = updatedStudent.Name;
            student.Department = updatedStudent.Department;
            student.Age = updatedStudent.Age;
            student.Email = updatedStudent.Email;

            _logger.LogInformation("Student with ID {StudentId} updated successfully", id);

            return Ok(student);
        }

        // DELETE: api/students/1
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                _logger.LogWarning("Cannot delete. Student with ID {StudentId} was not found", id);

                return NotFound("Student not found");
            }

            students.Remove(student);

            _logger.LogInformation("Student with ID {StudentId} deleted successfully", id);

            return Ok("Student deleted successfully");
        }
    }
}
