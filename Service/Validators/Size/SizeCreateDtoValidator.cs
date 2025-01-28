using FluentValidation;
using Service.Helpers.DTOs.Size;

namespace Service.Validators.Size
{
    public class SizeCreateDtoValidator : AbstractValidator<SizeCreateDto>
    {
        public SizeCreateDtoValidator()
        {
            RuleFor(x => x.Value).NotEmpty().NotNull().WithMessage("Size Value cannot be empty!");
        }
    }
}
