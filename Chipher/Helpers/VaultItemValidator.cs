using Chipher.Models;
using FluentValidation;

namespace Chipher.Helpers;

public class VaultItemValidator : AbstractValidator<VaultItemInput>
{
    public VaultItemValidator()
    {
        RuleFor(x => x.SiteName)
            .NotEmpty().WithMessage("Укажите название сайта.")
            .MaximumLength(48).WithMessage("Название слишком длинное.");

        RuleFor(x => x.Url)
            .NotEmpty().WithMessage("Укажите URL сайта.")
            .Must(BeValidUrl).WithMessage("URL должен начинаться с http:// или https://.");

        RuleFor(x => x.Login)
            .NotEmpty().WithMessage("Укажите логин или email.")
            .MaximumLength(48).WithMessage("Логин слишком длинный.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Введите пароль.");
    }

    private static bool BeValidUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url)) return false;
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)) return false;
        return uri.Scheme == "http" || uri.Scheme == "https";
    }
}
