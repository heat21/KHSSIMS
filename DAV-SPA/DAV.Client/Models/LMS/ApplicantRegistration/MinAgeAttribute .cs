using System;
using System.ComponentModel.DataAnnotations;

public class MinAgeAttribute : ValidationAttribute
{
    private readonly int _minAge;

    public MinAgeAttribute(int minAge)
    {
        _minAge = minAge;
    }

    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value is DateTime birthDate)
        {
            var age = CalculateAge(birthDate);
            if (age < _minAge)
            {
                return new ValidationResult(ErrorMessage ?? $"You must be at least {_minAge} years old.");
            }
        }
        return ValidationResult.Success;
    }

    private int CalculateAge(DateTime birthDate)
    {
        var today = DateTime.Today;
        var age = today.Year - birthDate.Year;
        if (birthDate > today.AddYears(-age)) age--;
        return age;
    }
}
