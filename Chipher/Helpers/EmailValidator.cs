using System.Net.Mail;
using FluentValidation;

namespace Chipher.Helpers;

public class EmailValidator : AbstractValidator<string>
{
    public EmailValidator()
    {
        RuleFor(x => x)
            .NotEmpty().WithMessage("Email не может быть пустым")
            .MinimumLength(8).WithMessage("Email должен содержать минимум 8 символов")
            .EmailAddress().WithMessage("Введите корректный email адрес.");
    }
}