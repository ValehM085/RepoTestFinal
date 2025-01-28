using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using Service.Services;
using Service.Services.Interfaces;
using System.Reflection;

namespace Service
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddServicelayer(this IServiceCollection services)
        {
            services.AddControllers().AddFluentValidation(v => { v.RegisterValidatorsFromAssembly(Assembly.GetExecutingAssembly()); });
            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            services.AddScoped<IBrandService,BrandService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ICounterService, CounterService>();
            services.AddScoped<ISizeService, SizeService>();
            services.AddScoped<ISubCategoryService, SubCategoryService>();
            services.AddScoped<ITagService, TagService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IFileService, FileService>();
            services.AddScoped<IColorService, ColorService>();
            services.AddScoped<IAccountService, AccountService>();
			services.AddScoped<IEmailService, EmailService>();
			services.AddScoped<ITokenService, TokenService>();
			services.AddScoped<IBigSliderService, BigSliderService>();
			services.AddScoped<IExcelTransferService, ExcelTransferService>();
			services.AddScoped<IProductReviewService, ProductReviewService>();
			services.AddScoped<ISettingService, SettingService>();
            
            return services;
        }

    }
}
