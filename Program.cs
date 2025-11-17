using EmployeesApi.Data;
using EmployeesApi.Middleware;
using EmployeesApi.Repositories;
using EmployeesApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// DB connection
var conn = builder.Configuration.GetConnectionString("DefaultConnection")
           ?? "Server=localhost\\SQLEXPRESS;Database=EmployeesDb;Trusted_Connection=True;TrustServerCertificate=True;";

builder.Services.AddDbContext<AppDbContext>(opts => opts.UseSqlServer(conn));

// DI for repo/service
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();

// Controllers + custom model validation response
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // Customize the automatic 400 response for model validation failures
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(kvp => kvp.Value.Errors.Count > 0)
                .Select(kvp => new
                {
                    field = kvp.Key,
                    errors = kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                })
                .ToArray();

            var result = new BadRequestObjectResult(new
            {
                error = "Validation failed",
                details = errors
            });

            result.ContentTypes.Add("application/json");
            return result;
        };
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Global error handler middleware (must be early)
app.UseApiErrorHandling();

app.UseSwagger();
app.UseSwaggerUI();

// map controllers
app.MapControllers();

app.Run();
