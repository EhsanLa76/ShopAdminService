using AutoMapper;
using ShopAdminService.Entity.Categori;
using ShopAdminService.Entity.Product;
using ShopAdminService.Entity.Product.Property;
using ShopAdminService.Models.DtoModel;
using ShopAdminService.Models.DtoModel.CategoryDto;
using ShopAdminService.Models.DtoModel.ProductDto;
using ShopAdminService.Models.DtoModel.ProductPropertyDto;

namespace ShopAdminService.Mapper
{
    public class AutoMapper : Profile
    {
        public AutoMapper()
        {
            CreateMap<Sub, SubDto>().ReverseMap();
            CreateMap<Sub, GetSubDto>().ReverseMap();

            CreateMap<Category, AddCategorDto>().ReverseMap();
            CreateMap<Category, GetCategoryDto>()
               //.ForMember(a => a.Text, b => b
              // .MapFrom(c => c.Sub1.Text + c.Sub2.Text + c.Sub3.Text))
               .ReverseMap();


            CreateMap<PropertyCategory, PropertyCategoryDto>().ReverseMap();
            CreateMap<ProductProperty, ProductPropertyDto>().ReverseMap();
            CreateMap<ProductProperty, UpdateProductPropertyDto>().ReverseMap();


            CreateMap<ProductDetail, ProductDtailDto>().ReverseMap();



            CreateMap<ProductEnt, ProductDto>().ReverseMap();
            CreateMap<ProductEnt, GetProductDto>().ReverseMap();

            CreateMap<ProductDetail, Get_verProductDetailDto>()
                .ForMember(a=>a.PropertyName,b=>b.MapFrom(c=>c.Property.Text))
                .ForMember(a=>a.PartName,b=>b.MapFrom(c=>c.Part.ProductName))
                .ReverseMap();

            CreateMap<ProductEnt, GetProductwithDetailDto>()
               .ForMember(a => a.CategoryName, b => b
               .MapFrom(c => c.Category.Text)).ReverseMap();

        }
    }
}
