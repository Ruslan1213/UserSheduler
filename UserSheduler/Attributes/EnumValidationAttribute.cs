using System.ComponentModel.DataAnnotations;

namespace UserSheduler.Attributes;

public class EnumValidationAttribute : ValidationAttribute
{
    private readonly Type _enumType;

    public EnumValidationAttribute(Type enumType)
    {
        if (!enumType.IsEnum)
        {
            throw new ArgumentException("Provided type must be an enum.");
        }
        _enumType = enumType;
    }

    protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null || Enum.IsDefined(_enumType, value))
        {
            return ValidationResult.Success!;
        }

        return new ValidationResult($"The value '{value}' is not valid for enum type '{_enumType.Name}'.");
    }
}
