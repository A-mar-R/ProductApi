using Application.DTOs.Items;
using AutoMapper;
using Domain.Entities;

namespace Application.Mapping;

public class ItemProfile : Profile
{
    public ItemProfile()
    {
        CreateMap<Item, ItemResponse>();

        CreateMap<CreateItemRequest, Item>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.Product, opt => opt.Ignore());

        CreateMap<UpdateItemRequest, Item>()
    .ForMember(d => d.Id, opt => opt.Ignore())
    .ForMember(d => d.ProductId, opt => opt.Ignore())
    .ForMember(d => d.Product, opt => opt.Ignore());
    }
}