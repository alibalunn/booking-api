using BookingManagementSystem.Application.DTOs.Requests.EmployeeRequest;
using BookingManagementSystem.Application.Interfaces.Managers;
using BookingManagementSystem.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace BookingManagementSystem.WebApi.Controllers
{
    [Route("employees")]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeManager _employeeManager;
        public EmployeeController(IEmployeeManager employeeManager)
        {
            _employeeManager = employeeManager;
        }

        [HttpPost]
        public async Task<IActionResult> AddEmployee([FromBody]EmployeeRequestDto employee)
        {
            await _employeeManager.AddEmployeeAsync(employee);

            return Ok(new
            {
                Employee = employee,
                Message = "Kullanıcı başarılı şekilde eklendi"
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetFilteredEmployees([FromQuery] EmployeeFilterRequestDto employeeFilter)
        {
            return Ok(new
            {
                Employees = await _employeeManager.GetFilteredEmployeesAsync(employeeFilter),
                Messagea = "Employees başarılı şekilde getirildi."
            });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetEmployee([FromRoute] int id)
        {
            var employee = await _employeeManager.GetEmployeeByIdAsync(id);

            return Ok(new
            {
                Employee = employee,
                Message = "Başarılı şekilde getirildi."
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateEmployee([FromRoute] int id, [FromBody] EmployeeRequestDto employee)
        {
            await _employeeManager.UpdateEmployeeAsync(id, employee);

            return Ok(new
            {
                Employee = employee,
                Message = "Başarılı şekilde güncellendi."
            });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> RemoveEmployeeAsync(int id)
        {
            await _employeeManager.RemoveEmployeeAsync(id);

            return Ok(new
            {
                Id = id,
                Message = "Kullanıcı başarılı şekilde silindi"
            });
        }
    }
}
