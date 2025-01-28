using AutoMapper;
using Domain.Entities;
using Service.Helpers.DTOs.Account;
using Service.Helpers.DTOs.BigSlider;
using Service.Helpers.DTOs.Brand;
using Service.Helpers.DTOs.Category;
using Service.Helpers.DTOs.Color;
using Service.Helpers.DTOs.Counter;
using Service.Helpers.DTOs.Product;
using Service.Helpers.DTOs.ProductReview;
using Service.Helpers.DTOs.Setting;
using Service.Helpers.DTOs.Size;
using Service.Helpers.DTOs.SubCategory;
using Service.Helpers.DTOs.Tag;

namespace Service.Helpers.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region Brands
            CreateMap<Brand,BrandDto>()
                .ForMember(x=>x.ProductNames,x=>x.MapFrom(x=>x.Products.Select(x=>x.Name)));
            CreateMap<BrandCreateDto, Brand>();
            CreateMap<BrandEditDto, Brand>()
                .ForAllMembers(opts =>
                {
                    opts.AllowNull();
                    opts.Condition((src, dest, srcMember) => srcMember != null);
                });
            #endregion

            #region Colors
            CreateMap<Color, ColorDto>();
            CreateMap<ColorCreateDto, Color>();
            CreateMap<ColorEditDto, Color>()
                .ForAllMembers(opts =>
                {
                    opts.AllowNull();
                    opts.Condition((src, dest, srcMember) => srcMember != null);
                });
            #endregion

            #region Categories
            CreateMap<Category,CategoryDto>()
                .ForMember(x=>x.Products,x=>x.MapFrom(x=>x.Products.Select(x=>x.Name)))
                .ForMember(x=>x.SubCategories,x=>x.MapFrom(x=>x.SubCategories.Select(x=>x.Name)));
            CreateMap<CategoryCreateDto, Category>();
            CreateMap<CategoryEditDto, Category>()
                .ForAllMembers(opts =>
                {
                    opts.AllowNull();
                    opts.Condition((src, dest, srcMember) => srcMember != null);
                });
            #endregion

            #region Counters
            CreateMap<Counter, CounterDto>();
            CreateMap<CounterCreateDto, Counter>();
            CreateMap<CounterEditDto, Counter>()
                .ForAllMembers(opts =>
                {
                    opts.AllowNull();
                    opts.Condition((src, dest, srcMember) => srcMember != null);
                });
            #endregion

            #region Products
            CreateMap<Product, ProductDto>()
                .ForMember(x => x.Sizes, x => x.MapFrom(x=>x.ProductSizes.Select(x=>x.Size)))
                .ForMember(x => x.Tags, x => x.MapFrom(x=>x.ProductTags.Select(x=>x.Tag)))
                .ForMember(x => x.Colors, x => x.MapFrom(x=>x.ProductColors.Select(x=>x.Color)))
                .ForMember(x => x.Images, x => x.MapFrom(x => x.ProductImages.Select(x => x.Image)))
                .ForMember(x => x.CategoryName, x => x.MapFrom(x => x.Category.Name))
                .ForMember(x => x.SubCategoryName, x => x.MapFrom(x => x.SubCategory.Name))
                .ForMember(x => x.BrandName, x => x.MapFrom(x => x.Brand.Name))
                ;
            CreateMap<ProductCreateDto, Product>()
                .ForMember(x => x.ProductTags, x => x.MapFrom(x => x.TagIds.Select(tagId => new ProductTag { TagId = tagId })))
                .ForMember(x => x.ProductSizes, x => x.MapFrom(x => x.SizeIds.Select(sizeId => new ProductSize { SizeId = sizeId })))
                .ForMember(x => x.ProductColors, x => x.MapFrom(x => x.ColorIds.Select(colorId => new ProductColor { ColorId = colorId })))
                ;
            CreateMap<ProductEditDto, Product>()
                .ForMember(x=>x.ProductSizes,x=>x.MapFrom(x=>x.SizeIds.Select(sizeId=> new  ProductSize { SizeId = sizeId })))
                .ForMember(x=>x.ProductTags,x=>x.MapFrom(x=>x.TagIds.Select(tagId=> new  ProductTag { TagId = tagId })))
                .ForMember(x=>x.ProductColors, x=>x.MapFrom(x=>x.ColorIds.Select(colorId=> new  ProductColor { ColorId = colorId })))
                .ForAllMembers(opts =>
                {
                    opts.AllowNull();
                    opts.Condition((src, dest, srcMember) => srcMember != null);
                });
            #endregion

            #region Sizes
            CreateMap<Size, SizeDto>()
                .ForMember(x => x.Products, x => x.MapFrom(x => x.ProductSizes.Select(x => x.Product.Name)));
            CreateMap<SizeCreateDto, Size>();
            CreateMap<SizeEditDto, Size>()
                .ForAllMembers(opts =>
                {
                    opts.AllowNull();
                    opts.Condition((src, dest, srcMember) => srcMember != null);
                });
            #endregion

            #region SubCategories
            CreateMap<SubCategory, SubCategoryDto>()
                .ForMember(x => x.CategoryName, x => x.MapFrom(x => x.Category.Name))
                .ForMember(x => x.Products, x => x.MapFrom(x => x.Products.Select(x=>x.Name)))
                ;
            CreateMap<SubCategoryCreateDto, SubCategory>();
            CreateMap<SubCategoryEditDto, SubCategory>()
                .ForAllMembers(opts =>
                {
                    opts.AllowNull();
                    opts.Condition((src, dest, srcMember) => srcMember != null);
                });
            #endregion

            #region Tags
            CreateMap<Tag, TagDto>()
                .ForMember(x => x.Products, x => x.MapFrom(x => x.ProductTags.Select(x=>x.Product.Name)))
                ;
            CreateMap<TagCreateDto, Tag>();
            CreateMap<TagEditDto, Tag>()
                .ForAllMembers(opts =>
                {
                    opts.AllowNull();
                    opts.Condition((src, dest, srcMember) => srcMember != null);
                });
            #endregion

            #region Account
            CreateMap<SignUpDto, AppUser>();
            CreateMap<AddCartDto, UserCart>();
            #endregion

            #region BigSliders
            CreateMap<BigSlider, BigSliderDto>()
                .ForMember(x=>x.CategoryName,x=>x.MapFrom(x=>x.Category.Name));
            CreateMap<BigSliderCreateDto, BigSlider>();
            CreateMap<BigSliderEditDto, BigSlider>()
				.ForAllMembers(opts =>
				{
					opts.AllowNull();
					opts.Condition((src, dest, srcMember) => srcMember != null);
				});
            #endregion

            #region Order
            CreateMap<Order, OrderDto>()
                .ForMember(x=>x.Email,x=>x.MapFrom(x=>x.AppUser.Email))
                .ForMember(x=>x.FullName,x=>x.MapFrom(x=>x.AppUser.FullName))
                ;
            CreateMap<OrderDetails,OrderDetailDto>()
                .ForMember(x=>x.ProductName,x=>x.MapFrom(x=>x.Product.Name))
				.ForMember(x=>x.Images,x=>x.MapFrom(x=>x.Product.ProductImages.Select(x=>x.Image)))
				.ForMember(x=>x.Status,x=>x.MapFrom(x=>x.Order.Status))
				.ForMember(x=>x.FullName, x=>x.MapFrom(x=>x.Order.AppUser.FullName))
				.ForMember(x=>x.Email, x=>x.MapFrom(x=>x.Order.AppUser.Email))
				.ForMember(x=>x.Username, x=>x.MapFrom(x=>x.Order.AppUser.UserName))
				.ForMember(x=>x.PostalCode, x=>x.MapFrom(x=>x.Order.AppUser.PostalCode))
				.ForMember(x=>x.City, x=>x.MapFrom(x=>x.Order.AppUser.City))
				.ForMember(x=>x.PhoneNumber, x=>x.MapFrom(x=>x.Order.AppUser.PhoneNumber))
                ;
            #endregion

            #region ProductReview
            CreateMap<ProductReviewCreateDto, ProductReview>();
            CreateMap<ProductReview,ProductReviewDto>()
                .ForMember(x=>x.FullName,x=>x.MapFrom(x=>x.AppUser.FullName))
                .ForMember(x => x.ProductName,x=>x.MapFrom(x=>x.Product.Name))
                ;
            #endregion

            #region Settings
            CreateMap<SettingCreateDto, Setting>();
            CreateMap<SettingEditDto, Setting>();
            CreateMap<Setting, SettingDto>();
            #endregion

        }
	}
}
