using System.ComponentModel.DataAnnotations;
using DotNetEnv;
using first_net_api.src.endpoints;
using first_net_api.src.extensions;
using first_net_api.src.validation;

// 1. Load the .env file into the environment
// This makes variables available via Environment.GetEnvironmentVariable
Env.Load();

var employees = new List<Employee>
{
	Employee.createEmployee("John", "Doe"),
	Employee.createEmployee("Jane", "Smith"),
	Employee.createEmployee("Alice", "Johnson"),
};

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSingleton<EmployeeRepository>();
builder.Services.AddProblemDetails();
builder.Services.AddValidation();

// builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
	// app.UseSwagger();
	// app.UseSwaggerUI();
	// app.MapGet("/", () => Results.Redirect("/swagger"));
}

var employeeRoute = app.MapGroup("employees");

// populate the repository with initial data
var repository = app.Services.GetRequiredService<EmployeeRepository>();
foreach (var employee in employees)
{
	repository.Create(employee);
}

employeeRoute.GetAll(); // sets up handler for GET /employees
employeeRoute.GetById(); // sets up handler for GET /employees/{id}
employeeRoute.Create(); // sets up handler for POST /employees
employeeRoute.Update(); // sets up handler for PUT /employees/{id}
employeeRoute.Delete(); // sets up handler for DELETE /employees/{id}

var ollamaRoute = app.MapGroup("ollama");
ollamaRoute.GetAllModels(); // sets up handler for GET /ollama/models
ollamaRoute.QuickGenerate(); // sets up handler for POST /ollama/quick-generate
ollamaRoute.QuickGenerateWithThink(); // sets up handler for POST /ollama/quick-generate/think
ollamaRoute.Generate(); // sets up handler for POST /ollama/generate
ollamaRoute.GenerateWithThink(); // sets up handler for POST /ollama/generate/think
ollamaRoute.Summarize(); // sets up handler for POST /ollama/summarize
ollamaRoute.Humanize(); // sets up handler for POST /ollama/humanize

// employeeRoute.MapGet(
// 	"/",
// 	(EmployeeRepository repository) =>
// 	{
// 		return repository.GetAll();
// 	}
// );

// // csharpier-ignore
// employeeRoute.MapGet( "/{id:int}", (int id, EmployeeRepository repository) =>
// 	{
// 		var employee = repository.GetById(id);
// 		if (employee == null)
// 		{
// 			return Results.NotFound();
// 		}
// 		return Results.Ok(employee);
// 	}
// );

// // static bool validateObject<T>(T obj, out List<ValidationResult> validationProblems)
// // 	where T : class
// // {
// // 	validationProblems = new List<ValidationResult>();
// // 	var validationContext = new ValidationContext(obj);
// // 	return Validator.TryValidateObject(obj, validationContext, validationProblems, true);
// // }

// // csharpier-ignore
// employeeRoute.MapPost("/", (CreateEmployeeRequest employee, EmployeeRepository repository) =>
// 	{
// 		var isValid = Validation.validateObject(employee, out var validationProblems);
// 		if (!isValid)
// 		{
// 			return Results.BadRequest(validationProblems.ToValidationProblemDetails());
// 		}
// 		var newEmployee = Employee.createEmployee(
// 			firstName: employee.FirstName!,
// 			lastName: employee.LastName!,
// 			socialSecurityNumber: employee.SocialSecurityNumber,
// 			address: employee.Address
// 		);
// 		repository.Create(newEmployee);
// 		return Results.Created($"/employees/{newEmployee.Id}", newEmployee);
// 	}
// );

// employeeRoute.MapPut(
// 	"/{id:int}",
// 	(int id, UpdateEmployeeRequest updatedEmployee, EmployeeRepository repository) =>
// 	{
// 		var employee = repository.GetById(id);
// 		if (employee == null)
// 		{
// 			return Results.NotFound();
// 		}

// 		employee.SocialSecurityNumber =
// 			updatedEmployee.SocialSecurityNumber ?? employee.SocialSecurityNumber;
// 		employee.Address = updatedEmployee.Address ?? employee.Address;
// 		return Results.Ok(employee);
// 	}
// );

// employeeRoute.MapDelete(
// 	"/{id:int}",
// 	(int id, EmployeeRepository repository) =>
// 	{
// 		var employee = repository.GetById(id);
// 		if (employee == null)
// 		{
// 			return Results.NotFound();
// 		}
// 		repository.Delete(employee);
// 		return Results.NoContent();
// 	}
// );

app.Run();

public partial class Program { }
