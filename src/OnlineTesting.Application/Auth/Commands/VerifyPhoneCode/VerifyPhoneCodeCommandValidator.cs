using FluentValidation;

namespace OnlineTesting.Application.Auth.Commands.VerifyPhoneCode;

public class VerifyPhoneCodeCommandValidator : AbstractValidator<VerifyPhoneCodeCommand>
{
    public VerifyPhoneCodeCommandValidator()
    {
        RuleFor(x => x.Phone).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Code).NotEmpty().Length(4, 8);
    }
}
