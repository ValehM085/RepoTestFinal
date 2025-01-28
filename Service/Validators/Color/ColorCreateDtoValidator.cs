using FluentValidation;
using Service.Helpers.DTOs.Color;

namespace Service.Validators.Color
{
    public class ColorCreateDtoValidator : AbstractValidator<ColorCreateDto>
    {
        public ColorCreateDtoValidator()
        {
            RuleFor(x=>x.Name).NotNull().NotEmpty().WithMessage("Name cannot be empty or null");
            RuleFor(x=>x.Code).NotNull().NotEmpty().WithMessage("Name cannot be empty or null");
        }
    }
}
