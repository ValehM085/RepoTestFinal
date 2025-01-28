using FluentValidation;
using Service.Helpers.DTOs.Setting;

namespace Service.Validators.Setting
{
	public class SettingEditDtoValidator : AbstractValidator<SettingEditDto>
	{
        public SettingEditDtoValidator()
        {
            RuleFor(x => x.Key).NotEmpty().NotNull();
            RuleFor(x => x.Value).NotEmpty().NotNull();
		}
    }
}
