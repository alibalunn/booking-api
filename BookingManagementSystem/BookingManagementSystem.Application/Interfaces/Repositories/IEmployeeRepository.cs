using BookingManagementSystem.Application.DTOs.Requests.EmployeeRequest;
using BookingManagementSystem.Domain.Entities;

namespace BookingManagementSystem.Application.Interfaces.Repositories
{
    public interface IEmployeeRepository : IRepository<Employee>
    {
        public Task<bool> HasEmployeeWithPhoneOrEmailAsync(string phone, string email);
        public Task<int> ExecuteDeleteAsync(int id);
        public Task<int> ExecuteUpdateAsync(int id, EmployeeRequestDto employee);
        public Task<ICollection<Employee>> GetFilteredEmployeesAsync(EmployeeFilterRequestDto employeeFilter);
    }
}
