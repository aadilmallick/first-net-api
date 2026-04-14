using System;
using first_net_api.src.extensions;
using first_net_api.src.validation;

namespace first_net_api.src.endpoints;

public static class EmployeeEndpoints
{
	public static void GetAll(this RouteGroupBuilder group)
	{
		group.MapGet(
			"/",
			(EmployeeRepository repository) =>
			{
				return repository.GetAll();
			}
		);
	}

	public static void Create(this RouteGroupBuilder group)
	{
		group.MapPost(
			"/",
			(CreateEmployeeRequest employee, EmployeeRepository repository) =>
			{
				var isValid = Validation.validateObject(employee, out var validationProblems);
				if (!isValid)
				{
					return Results.BadRequest(validationProblems.ToValidationProblemDetails());
				}
				var newEmployee = Employee.createEmployee(
					firstName: employee.FirstName!,
					lastName: employee.LastName!,
					socialSecurityNumber: employee.SocialSecurityNumber,
					address: employee.Address
				);
				repository.Create(newEmployee);
				return Results.Created($"/employees/{newEmployee.Id}", newEmployee);
			}
		);
	}

	public static void GetById(this RouteGroupBuilder group)
	{
		group.MapGet(
			"/{id:int}",
			(int id, EmployeeRepository repository) =>
			{
				var employee = repository.GetById(id);
				if (employee == null)
				{
					return Results.NotFound();
				}
				return Results.Ok(employee);
			}
		);
	}

	public static void Update(this RouteGroupBuilder group)
	{
		group.MapPut(
			"/{id:int}",
			(int id, UpdateEmployeeRequest updatedEmployee, EmployeeRepository repository) =>
			{
				var employee = repository.GetById(id);
				if (employee == null)
				{
					return Results.NotFound();
				}

				employee.SocialSecurityNumber =
					updatedEmployee.SocialSecurityNumber ?? employee.SocialSecurityNumber;
				employee.Address = updatedEmployee.Address ?? employee.Address;
				return Results.Ok(employee);
			}
		);
	}

	public static void Delete(this RouteGroupBuilder group)
	{
		group.MapDelete(
			"/{id:int}",
			(int id, EmployeeRepository repository) =>
			{
				var employee = repository.GetById(id);
				if (employee == null)
				{
					return Results.NotFound();
				}
				repository.Delete(employee);
				return Results.NoContent();
			}
		);
	}
}
