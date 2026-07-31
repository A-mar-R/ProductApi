using Application.DTOs.Products;
using AutoMapper;
using Domain.Entities;

namespace Application.Mapping;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductResponse>();

        CreateMap<CreateProductRequest, Product>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.CreatedOn, opt => opt.Ignore())
            .ForMember(d => d.ModifiedBy, opt => opt.Ignore())
            .ForMember(d => d.ModifiedOn, opt => opt.Ignore())
            .ForMember(d => d.Items, opt => opt.Ignore());

        CreateMap<UpdateProductRequest, Product>()
     .ForMember(d => d.Id, opt => opt.Ignore())
     .ForMember(d => d.CreatedBy, opt => opt.Ignore())
     .ForMember(d => d.CreatedOn, opt => opt.Ignore())
     .ForMember(d => d.ModifiedOn, opt => opt.Ignore())
     .ForMember(d => d.Items, opt => opt.Ignore());
    }
}