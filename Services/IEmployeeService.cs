using EmployeesApi.Dtos;
using EmployeesApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeesApi.Services
{
    public interface IEmployeeService
    {
        Task<IEnumerable<Employee>> GetAllAsync();
        Task<Employee?> GetByIdAsync(int id);
        Task<(bool IsSuccess, Employee? Employee, string? Error)> CreateAsync(CreateEmployeeDto dto);
    }
}
