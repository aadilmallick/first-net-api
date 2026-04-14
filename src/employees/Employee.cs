using System.ComponentModel.DataAnnotations;

public record AddressInfo
{
	public string? Address1 { get; set; }
	public string? Address2 { get; set; }
	public string? City { get; set; }
	public string? State { get; set; }
	public string? ZipCode { get; set; }
	public string? PhoneNumber { get; set; }
	public string? Email { get; set; }
}

public class Employee
{
	private static int _idCounter = 1;

	public static Employee createEmployee(
		string firstName,
		string lastName,
		string? socialSecurityNumber = null,
		AddressInfo? address = null
	)
	{
		return new Employee
		{
			Id = _idCounter++,
			FirstName = firstName,
			LastName = lastName,
			SocialSecurityNumber = socialSecurityNumber,
			Address = address,
		};
	}

	public required int Id { get; init; }
	public required string FirstName { get; set; }
	public required string LastName { get; set; }
	public string FullName => $"{FirstName} {LastName}";
	public string? SocialSecurityNumber { get; set; }
	public AddressInfo? Address { get; set; }
}

public record CreateEmployeeRequest(
	[Required(AllowEmptyStrings = false)] string? FirstName,
	[Required(AllowEmptyStrings = false)] string? LastName,
	string? SocialSecurityNumber,
	AddressInfo? Address
);

public record UpdateEmployeeRequest(
	string? SocialSecurityNumber = null,
	AddressInfo? Address = null
);
