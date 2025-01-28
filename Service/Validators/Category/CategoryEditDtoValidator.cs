using FluentValidation;
using Service.Helpers.DTOs.Category;

namespace Service.Validators.Category
{
    public class CategoryEditDtoValidator : AbstractValidator<CategoryEditDto>
    {
        public CategoryEditDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().NotNull().WithMessage("Name cannot be empty!");
        }
    }
}
