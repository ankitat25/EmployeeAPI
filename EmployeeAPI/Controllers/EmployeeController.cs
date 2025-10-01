using Microsoft.AspNetCore.Mvc;
using EmployeeAPI.DAL;

namespace EmployeeAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeDAL _dal;

        public EmployeeController(IConfiguration configuration)
        {
            _dal = new EmployeeDAL(configuration);
        }

        [HttpGet]
        public IActionResult GetEmployees(int page = 1, int pageSize = 5)
        {
            var employees = _dal.GetEmployees(page, pageSize);
            return Ok(employees);
        }
    }
}
