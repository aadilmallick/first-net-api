public class EmployeeRepository : IRepository<Employee>
{
	private readonly List<Employee> _employees = new();

	public Employee? GetById(int id)
	{
		return _employees.FirstOrDefault(e => e.Id == id);
	}

	public IEnumerable<Employee> GetAll()
	{
		return _employees;
	}

	public void Create(Employee entity)
	{
		if (entity == null)
		{
			throw new ArgumentNullException(nameof(entity));
		}
		var entityWithId = Employee.createEmployee(
			entity.FirstName,
			entity.LastName,
			entity.SocialSecurityNumber,
			entity.Address
		);
		_employees.Add(entityWithId);
	}

	public void Update(Employee entity)
	{
		if (entity == null)
		{
			throw new ArgumentNullException(nameof(entity));
		}
		var existingEmployee = GetById(entity.Id);
		if (existingEmployee != null)
		{
			existingEmployee.FirstName = entity.FirstName;
			existingEmployee.LastName = entity.LastName;
		}
	}

	public void Delete(Employee entity)
	{
		if (entity == null)
		{
			throw new ArgumentNullException(nameof(entity));
		}
		_employees.Remove(entity);
	}
}
