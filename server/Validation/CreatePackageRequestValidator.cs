using FluentValidation;
using Server.DTOs;

namespace Server.Validation
{
    public class CreatePackageRequestValidator : AbstractValidator<CreatePackageRequest>
    {
        public CreatePackageRequestValidator()
        {
            RuleFor(x => x.SenderName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.SenderAddress).NotEmpty().MaximumLength(200);
            RuleFor(x => x.SenderPhone).NotEmpty().MaximumLength(30);
            RuleFor(x => x.RecipientName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.RecipientAddress).NotEmpty().MaximumLength(200);
            RuleFor(x => x.RecipientPhone).NotEmpty().MaximumLength(30);
        }
    }
}