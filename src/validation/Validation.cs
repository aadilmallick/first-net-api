using System;
using System.ComponentModel.DataAnnotations;

namespace first_net_api.src.validation;

public class Validation
{
	public static bool validateObject<T>(T obj, out List<ValidationResult> validationProblems)
		where T : class
	{
		validationProblems = new List<ValidationResult>();
		var validationContext = new ValidationContext(obj);
		return Validator.TryValidateObject(obj, validationContext, validationProblems, true);
	}
}
