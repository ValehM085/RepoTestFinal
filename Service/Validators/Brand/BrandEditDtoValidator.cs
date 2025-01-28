using FluentValidation;
using Service.Helpers.DTOs.Brand;

namespace Service.Validators.Brand
{
    public class BrandEditDtoValidator : AbstractValidator<BrandEditDto>
    {
        public BrandEditDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().NotNull().WithMessage("Name cannot be empty!");
        }
    }
}
