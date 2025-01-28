using FluentValidation;
using Service.Helpers.DTOs.Setting;

namespace Service.Validators.Setting
{
	public class SettingCreateDtoValidator : AbstractValidator<SettingCreateDto>
	{
        public SettingCreateDtoValidator()
        {
			RuleFor(x => x.Key).NotEmpty().NotNull();
			RuleFor(x => x.Value).NotEmpty().NotNull();
		}
    }
}
