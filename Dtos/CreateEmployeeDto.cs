using System.ComponentModel.DataAnnotations;

namespace EmployeesApi.Dtos
{
    public record CreateEmployeeDto
    {
        [Required(ErrorMessage = "Name is required")]
        [MinLength(1, ErrorMessage = "Name cannot be empty")]
        public string? Name { get; init; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Email is not a valid email address")]
        public string? Email { get; init; }

        public string? Department { get; init; }

        [Range(0, double.MaxValue, ErrorMessage = "Salary must be zero or positive")]
        public decimal Salary { get; init; }
    }
}
