using System.ComponentModel.DataAnnotations;

namespace ProvaAPI.Domain.Validations
{
    public class CpfValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null || string.IsNullOrWhiteSpace(value.ToString()))
                return ValidationResult.Success;

            var cpf = new string(value.ToString()!.Where(char.IsDigit).ToArray());

            if (cpf.Length != 11 || cpf.Distinct().Count() == 1)
                return new ValidationResult(ErrorMessage ?? "CPF invalido.");

            for (int j = 9; j < 11; j++)
            {
                int sum = 0;
                for (int i = 0; i < j; i++)
                    sum += (cpf[i] - '0') * (j + 1 - i);

                int remainder = sum % 11;
                int digit = remainder < 2 ? 0 : 11 - remainder;

                if (cpf[j] - '0' != digit)
                    return new ValidationResult(ErrorMessage ?? "CPF invalido.");
            }

            return ValidationResult.Success;
        }
    }
}
