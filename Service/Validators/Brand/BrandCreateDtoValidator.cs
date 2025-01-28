using FluentValidation;
using Service.Helpers.DTOs.Brand;

namespace Service.Validators.Brand
{
    public class BrandCreateDtoValidator : AbstractValidator<BrandCreateDto>
    {
        public BrandCreateDtoValidator()
        {
            RuleFor(x=>x.Name).NotEmpty().NotNull().WithMessage("Name cannot be empty!");
        }
    }
}
