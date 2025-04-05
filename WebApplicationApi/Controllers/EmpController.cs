using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WebApplicationApi.Models.Domin;
using WebApplicationApi.Repository;

namespace WebApplicationApi.Controllers
{
    [Route("api/[controller]")]

    [ApiController]
    public class EmpController : ControllerBase
    {
        private readonly EmpRepositry _repositories;
        public EmpController(EmpRepositry repositorys)
        {
            _repositories = repositorys;
        }
        [HttpGet]
        public ActionResult<List<Employee>> Geteemployee()
        {
            return _repositories.GetEmployees();

        }
        [HttpGet("{id}")]
        public ActionResult<Employee> GetEmployee(int id)
        {
            var employee = _repositories.GetEmployeeId(id);


            if (employee == null)
            {
                return NotFound();
            }
            return employee;
        }
        [HttpPost]
        public IActionResult CreateEmp([FromBody] Employee employee)
        {
            if (_repositories.CreateEmp(employee))

                return Ok(new { message = "Added successfully" });

            return BadRequest(new { message = "Doesn't Added details" });

        }
        [HttpPut("{id}")]
        public IActionResult UpdateEmp(int id, [FromBody] Employee employee)
        {
            if (_repositories.UpdateEmp(employee))
            {
                return Ok(new { message = "Updated successfully" });

            }
            //if (id != employee.Id)

            //{
            //    return BadRequest(new { message = "Not Upadete" });
            //}
            return NotFound ();
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteEmp(int id)
        {
            if (_repositories.DeleteEmp(id))

                return Ok(new { message = "Deleted successully"+id });

            return NotFound ();

                               
        }

    }
}

