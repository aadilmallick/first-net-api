using Microsoft.AspNetCore.Mvc.Testing;

namespace TestProject1;

using System.Net;
using System.Net.Http.Json;

public class BasicTests : IClassFixture<WebApplicationFactory<Program>>
{
	private readonly WebApplicationFactory<Program> _factory;

	public BasicTests(WebApplicationFactory<Program> factory)
	{
		_factory = factory;
	}

	[Fact]
	public async Task GetEmployees_ReturnsOk()
	{
		var client = _factory.CreateClient();
		var response = await client.GetAsync("/employees");
		Assert.True(response.IsSuccessStatusCode);
	}

	[Fact]
	public async Task GetEmployeeById_ReturnsOkResult()
	{
		var client = _factory.CreateClient();
		var response = await client.GetAsync("/employees/1");

		response.EnsureSuccessStatusCode();
	}

	[Fact]
	public async Task CreateEmployee_ReturnsCreatedResult()
	{
		var client = _factory.CreateClient();
		var response = await client.PostAsJsonAsync("/employees", Employee.createEmployee("John", "Doe"));

		response.EnsureSuccessStatusCode();
	}

	[Fact]
	public async Task CreateEmployee_ReturnsBadRequestResult()
	{
		var client = _factory.CreateClient();
		var response = await client.PostAsJsonAsync("/employees", new { });

		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
	}

	[Fact]
	public async Task UpdateEmployee_ReturnsOkResult()
	{
		var client = _factory.CreateClient();
		var response = await client.PutAsJsonAsync(
			"/employees/1",
			new UpdateEmployeeRequest
			{
				SocialSecurityNumber = "123-45-6789",
				Address = new AddressInfo
				{
					Address1 = "123 Main St",
					City = "Anytown",
					State = "CA",
					ZipCode = "12345",
					PhoneNumber = "555-1234",
					Email = "john.doe@example.com",
				},
			}
		);
		response.EnsureSuccessStatusCode();
		Assert.NotNull(response.Content);
		var updatedEmployee = await response.Content.ReadFromJsonAsync<Employee>();
		Assert.NotNull(updatedEmployee);
		Assert.Equal("123-45-6789", updatedEmployee.SocialSecurityNumber);
		Assert.NotNull(updatedEmployee.Address);
		Assert.Equal("123 Main St", updatedEmployee.Address.Address1);
		Assert.Equal("Anytown", updatedEmployee.Address.City);
		Assert.Equal("CA", updatedEmployee.Address.State);
		Assert.Equal("12345", updatedEmployee.Address.ZipCode);
		Assert.Equal("555-1234", updatedEmployee.Address.PhoneNumber);
	}
}
