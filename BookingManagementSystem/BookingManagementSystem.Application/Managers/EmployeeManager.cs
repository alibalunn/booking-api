using BookingManagementSystem.Application.DTOs.Requests.EmployeeRequest;
using BookingManagementSystem.Application.DTOs.Responses;
using BookingManagementSystem.Application.Interfaces.Managers;
using BookingManagementSystem.Application.Interfaces.Services.EmployeeService;

namespace BookingManagementSystem.Application.Managers
{
    public class EmployeeManager : IEmployeeManager
    {
        private readonly IEmployeeService _employeeService;
        public EmployeeManager(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public async Task AddEmployeeAsync(EmployeeRequestDto employee)
        {
            await _employeeService.AddAsync(employee);
        }

        public async Task<EmployeeResponseDto> GetEmployeeByIdAsync(int id)
        {
            return await _employeeService.GetEmployeeByIdAsync(id);
        }

        public async Task<ICollection<EmployeeResponseDto>> GetFilteredEmployeesAsync(EmployeeFilterRequestDto employeeFilter)
        {
            return await _employeeService.GetFilteredEmployeesAsync(employeeFilter);
        }

        public async Task RemoveEmployeeAsync(int id)
        {
            await _employeeService.RemoveAsync(id);
        }

        public async Task UpdateEmployeeAsync(int id, EmployeeRequestDto employee)
        {
            await _employeeService.UpdateAsync(id, employee);
        }
    }
}
