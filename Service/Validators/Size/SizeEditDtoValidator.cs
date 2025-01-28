using FluentValidation;
using Service.Helpers.DTOs.Size;

namespace Service.Validators.Size
{
    public class SizeEditDtoValidator : AbstractValidator<SizeEditDto>
    {
        public SizeEditDtoValidator()
        {
            RuleFor(x => x.Value).NotEmpty().NotNull().WithMessage("Size Value cannot be empty!");
        }
    }
}
