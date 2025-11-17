namespace EmployeesApi.Dtos
{
    public record EmployeeResponseDto(int Id, string Name, string Email, string? Department, decimal Salary);
}
