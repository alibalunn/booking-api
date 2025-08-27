using BookingManagementSystem.Application.DTOs.Requests.EmployeeRequest;
using BookingManagementSystem.Application.Interfaces.Repositories;
using BookingManagementSystem.Application.Interfaces.Services.Filters;
using BookingManagementSystem.Application.Services.Filters;
using BookingManagementSystem.Domain.Entities;
using BookingManagementSystem.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace BookingManagementSystem.Persistence.Repositories
{
    public class EmployeeRepository : Repository<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(BookingDbContext context) : base(context)
        {
        }

        public async Task<int> ExecuteDeleteAsync(int id)
        {
            return await Table
                .Where(e => e.Id == id)
                .ExecuteDeleteAsync();
        }

        public async Task<int> ExecuteUpdateAsync(int id, EmployeeRequestDto employee)
        {
            return await Table
                .Where(e => e.Id == id)
                .ExecuteUpdateAsync(e => e
                .SetProperty(e => e.FirstName, employee.FirstName)
                .SetProperty(e => e.LastName, employee.LastName)
                .SetProperty(e => e.Phone, employee.Phone)
                .SetProperty(e => e.Email, employee.Email)
                .SetProperty(e => e.BirthDate, employee.BirthDate)
                .SetProperty(e => e.Gender, employee.Gender));
        }

        public async Task<ICollection<Employee>> GetFilteredEmployeesAsync(EmployeeFilterRequestDto employeeFilter)
        {
            var query = GetFilteredEmployeesAsync(builder =>
            {
                builder
                .SetProperty(e => e.FirstName)
                .Contains(employeeFilter.FirstName)
                .SetProperty(e => e.LastName)
                .Contains(employeeFilter.LastName)
                .SetProperty(e => e.Email)
                .Contains(employeeFilter.Email)
                .SetProperty(e => e.Phone)
                .Contains(employeeFilter.Phone)
                .WithPagination(employeeFilter.PageNumber, employeeFilter.PageSize);
            });

            return await query.ToListAsync();
        }

        public async Task<bool> HasEmployeeWithPhoneOrEmailAsync(string phone, string email)
            => await Table.AnyAsync(e => e.Email == email || e.Phone == phone);

        private IQueryable<Employee> GetFilteredEmployeesAsync(Action<IFilterBuilder<Employee>> buildFilter)
        {
            var builder = new FilterBuilder<Employee>(Table);
            buildFilter(builder);

            return builder.Build();
        }
    }
}
