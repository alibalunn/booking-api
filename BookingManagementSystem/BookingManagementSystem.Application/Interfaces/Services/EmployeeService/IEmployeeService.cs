using BookingManagementSystem.Application.DTOs.Requests.EmployeeRequest;
using BookingManagementSystem.Application.DTOs.Responses;

namespace BookingManagementSystem.Application.Interfaces.Services.EmployeeService
{
    public interface IEmployeeService
    {
        public Task AddAsync(EmployeeRequestDto employee);
        public Task RemoveAsync(int id);
        public Task<ICollection<EmployeeResponseDto>> GetFilteredEmployeesAsync(EmployeeFilterRequestDto employeeFilter);
        public Task UpdateAsync(int id, EmployeeRequestDto employee);
        public Task<EmployeeResponseDto> GetEmployeeByIdAsync(int id);
    }
}
