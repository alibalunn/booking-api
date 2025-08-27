using BookingManagementSystem.Application.DTOs.Requests.EmployeeRequest;
using BookingManagementSystem.Application.DTOs.Responses;
using BookingManagementSystem.Application.Interfaces.Repositories;
using BookingManagementSystem.Application.Interfaces.Services.EmployeeService;
using BookingManagementSystem.Domain.Constants;
using BookingManagementSystem.Domain.Entities;
using BookingManagementSystem.Domain.Exceptions;

namespace BookingManagementSystem.Application.Services.EmployeeService
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }
        public async Task AddAsync(EmployeeRequestDto employee)
        {
            bool existUser = await _employeeRepository.HasEmployeeWithPhoneOrEmailAsync(employee.Phone, employee.Email);

            if (existUser)
                throw new DomainValidationException("Bu telefon numarası veya email kullanılmış.", ErrorCodes.AlreadyExists);

            await _employeeRepository.AddAsync(new Employee
            {
                BirthDate = employee.BirthDate,
                Email = employee.Email,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Gender = employee.Gender,
                Phone = employee.Phone,
            });
        }

        public async Task<EmployeeResponseDto> GetEmployeeByIdAsync(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);

            if (employee == null)
                throw new DomainValidationException("Böyle bir employee bulunamadi", ErrorCodes.NotFound);

            return new EmployeeResponseDto
            {
                EmployeeId = employee.Id,
                BirthDate = employee.BirthDate,
                Email = employee.Email,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Gender = employee.Gender,
                ImagePath = employee.ImagePath,
                Phone = employee.Phone,
            };
        }

        public async Task<ICollection<EmployeeResponseDto>> GetFilteredEmployeesAsync(EmployeeFilterRequestDto employeeFilter)
        {
            var employees = await _employeeRepository.GetFilteredEmployeesAsync(employeeFilter);

            if (employees.Count == 0)
                throw new DomainValidationException("Employee bulunamadi", ErrorCodes.NotFound);

            return employees.Select(e => new EmployeeResponseDto
            {
                BirthDate= e.BirthDate,
                Email= e.Email,
                EmployeeId = e.Id,
                FirstName= e.FirstName,
                Gender= e.Gender,
                ImagePath = e.ImagePath,
                LastName= e.LastName,
                Phone = e.Phone
            }).ToList();
        }

        public async Task RemoveAsync(int id)
        {
            int affectedRows = await _employeeRepository.ExecuteDeleteAsync(id);

            if (affectedRows == 0)
                throw new DomainValidationException("Böyle bir employee sistemde yok.", ErrorCodes.NotFound);
        }

        public async Task UpdateAsync(int id, EmployeeRequestDto employee)
        {
            int affectedRows = await _employeeRepository.ExecuteUpdateAsync(id, employee);

            if (affectedRows == 0)
                throw new DomainValidationException("Böyle bir employee bulunamadi.", ErrorCodes.NotFound);
        }
    }
}
