using Microsoft.AspNetCore.Mvc;
using WEBAPI_CRUD_Collections.Models;
using WEBAPI_CRUD_Collections.Repository.StudentRepo;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WEBAPI_CRUD_Collections.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentRepository _repo;

        public StudentsController(IStudentRepository repo)
        {
            _repo = repo;
        }

        // GET: api/<StudentsController>
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            return Ok(_repo.GetStudents());
        }

        // GET api/<StudentsController>/5
        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            var temp = _repo.GetStudentById(id);
            if (temp == null)
                return NotFound();
            return Ok(temp);
        }

        // POST api/<StudentsController>
        [HttpPost]
        public IActionResult Add([FromBody] Student value)
        {
            _repo.Add(value);
            return Ok();

        }

        // PUT api/<StudentsController>/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, Student student)
        {
            if (id != student.RollNo)
                return BadRequest("RollNo mismatch");

            if (!_repo.Exists(student.RollNo))
                return NotFound();

            _repo.Update(student);
            return NoContent();
        }

        // DELETE api/<StudentsController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!_repo.Exists(id))
                return NotFound();

            _repo.Delete(id);
            return NoContent();
        }

        [HttpHead]
        public IActionResult Head()
        {
            var count = _repo.GetStudents().Count();
            Response.Headers.Add("Total-Student-Count", count.ToString());
            return Ok();
        }

        [HttpOptions]
        public IActionResult Options()
        {
            Response.Headers.Add("Allow", "GET, POST, PUT, PATCH, DELETE, HEAD, OPTIONS");
            return Ok();
        }
    }
}
