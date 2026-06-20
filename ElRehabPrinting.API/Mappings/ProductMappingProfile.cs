using AutoMapper;
using ElRehabPrinting.API.DTOs.Products;
using ElRehabPrinting.API.Models;
namespace ElRehabPrinting.API.Mappings
{
    public class ProductMappingProfile : Profile
    {
        public ProductMappingProfile()
        {
            CreateMap<CreateProductDto, Product>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Is_Active, o => o.Ignore())
                .ForMember(d => d.Created_At, o => o.Ignore())
                .ForMember(d => d.Updated_At, o => o.Ignore());

            CreateMap<CreateProductOptionDto, ProductOption>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Product_Id, o => o.Ignore())
                .ForMember(d => d.Is_Active, o => o.Ignore())
                .ForMember(d => d.Group_Name, o => o.MapFrom(s=>s.GroupName))
                .ForMember(d => d.Sort_Order, o => o.MapFrom(s=>s.SortOrder))
                .ForMember(d => d.Option_Name, o => o.MapFrom(s=>s.OptionName))
                .ForMember(d => d.Created_At, o => o.Ignore());

            CreateMap<UpdateProductOptionDto, ProductOption>()
                .ForMember(d => d.Group_Name, o => o.MapFrom(s => s.GroupName))
                .ForMember(d => d.Option_Name, o => o.MapFrom(s => s.OptionName))
                .ForMember(d => d.Sort_Order, o => o.MapFrom(s => s.SortOrder));

            CreateMap<Product, ProductResponseDto>();

            CreateMap<ProductOption, ProductOptionDto>()
                .ForMember(d => d.OptionName, o => o.MapFrom(s => s.Option_Name))
                .ForMember(d => d.GroupName, o => o.MapFrom(s => s.Group_Name))
                .ForMember(d => d.SortOrder, o => o.MapFrom(s => s.Sort_Order))
                .ForMember(d => d.Price_Modifier, o => o.MapFrom(s => s.Price_Modifier));
        }
    }
}

