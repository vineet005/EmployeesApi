using EmployeesApi.Dtos;
using EmployeesApi.Models;
using EmployeesApi.Repositories;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace EmployeesApi.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repo;
        public EmployeeService(IEmployeeRepository repo) => _repo = repo;

        public async Task<IEnumerable<Employee>> GetAllAsync()
            => await _repo.GetAllAsync();

        public async Task<Employee?> GetByIdAsync(int id)
            => await _repo.GetByIdAsync(id);

        public async Task<(bool IsSuccess, Employee? Employee, string? Error)> CreateAsync(CreateEmployeeDto dto)
        {
            // Extra defensive checks in service (controller already validates)
            if (string.IsNullOrWhiteSpace(dto.Name))
                return (false, null, "Name is required");

            if (string.IsNullOrWhiteSpace(dto.Email))
                return (false, null, "Email is required");

            if (dto.Salary < 0)
                return (false, null, "Salary must be zero or positive");

            var email = dto.Email!.Trim();

            var exists = await _repo.EmailExistsAsync(email);
            if (exists)
                return (false, null, "Email already in use");

            var emp = new Employee
            {
                Name = dto.Name.Trim(),
                Email = email,
                Department = dto.Department?.Trim(),
                Salary = dto.Salary
            };

            var created = await _repo.AddAsync(emp);
            return (true, created, null);
        }
    }
}
