using FluentValidation;

namespace OnlineTesting.Application.Auth.Commands.RequestPhoneCode;

public class RequestPhoneCodeCommandValidator : AbstractValidator<RequestPhoneCodeCommand>
{
    public RequestPhoneCodeCommandValidator()
    {
        RuleFor(x => x.Phone)
            .NotEmpty()
            .MaximumLength(30);
    }
}
