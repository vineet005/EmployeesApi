using EmployeesApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeesApi.Repositories
{
    public interface IEmployeeRepository
    {
        Task<Employee?> GetByIdAsync(int id);
        Task<IEnumerable<Employee>> GetAllAsync();
        Task<Employee> AddAsync(Employee employee);
        Task<bool> EmailExistsAsync(string email);
    }
}
