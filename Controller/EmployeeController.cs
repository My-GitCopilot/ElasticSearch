using ElasticSearch.Models;
using ElasticSearch.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ElasticSearch.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeService _service;

        public EmployeeController(EmployeeService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(Employee employee)
        {
            await _service.CreateEmployee(employee);

            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(
                await _service.GetEmployees());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var employee = await _service.GetEmployee(id);

            if (employee == null)
                return NotFound();

            return Ok(employee);
        }

        [HttpPut]
        public async Task<IActionResult> Update(Employee employee)
        {
            await _service.UpdateEmployee(employee);

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteEmployee(id);

            return Ok();
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchByName(string name)
        {
            var employees = await _service.SearchByNameAsync(name);

            return Ok(employees);
        }
    }
}
