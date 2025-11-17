using EmployeesApi.Dtos;
using EmployeesApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeesApi.Controllers
{
    [ApiController]
    [Route("employees")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _service;
        private readonly ILogger<EmployeesController> _logger;

        public EmployeesController(IEmployeeService service, ILogger<EmployeesController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // GET /employees
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var employees = await _service.GetAllAsync();
            return Ok(employees);
        }

        // GET /employees/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var emp = await _service.GetByIdAsync(id);
            if (emp == null)
                return NotFound(new { error = "Employee not found" });

            return Ok(emp);
        }

        // POST /employees
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateEmployeeDto? dto)
        {
            // Null body (empty request) -> explicit message
            if (dto == null)
            {
                return BadRequest(new { error = "Request body is missing or malformed JSON" });
            }

            // ModelState validation is handled by API behavior; but we still guard against unexpected states
            if (!ModelState.IsValid)
            {
                // This will not usually run because the InvalidModelStateResponseFactory will return earlier,
                // but we keep it for safety.
                var errors = ModelState.Where(kvp => kvp.Value.Errors.Count > 0)
                    .Select(kvp => new { field = kvp.Key, errors = kvp.Value.Errors.Select(e => e.ErrorMessage) });
                return BadRequest(new { error = "Validation failed", details = errors });
            }

            var (isSuccess, employee, error) = await _service.CreateAsync(dto);

            if (!isSuccess)
            {
                if (error == "Email already in use")
                    return Conflict(new { error });

                // generic client error from business rules
                return BadRequest(new { error });
            }

            // success
            return Created($"/employees/{employee!.Id}", employee);
        }
    }
}
