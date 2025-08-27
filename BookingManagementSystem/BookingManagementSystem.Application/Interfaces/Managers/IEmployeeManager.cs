using BookingManagementSystem.Application.DTOs.Requests.EmployeeRequest;
using BookingManagementSystem.Application.DTOs.Responses;

namespace BookingManagementSystem.Application.Interfaces.Managers
{
    public interface IEmployeeManager
    {
        public Task AddEmployeeAsync(EmployeeRequestDto employee);
        public Task RemoveEmployeeAsync(int id);
        public Task UpdateEmployeeAsync(int id, EmployeeRequestDto employee);
        public Task<EmployeeResponseDto> GetEmployeeByIdAsync(int id);
        public Task<ICollection<EmployeeResponseDto>> GetFilteredEmployeesAsync(EmployeeFilterRequestDto employeeFilter);
    }
}
