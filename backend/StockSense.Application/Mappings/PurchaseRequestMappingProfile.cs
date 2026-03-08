using AutoMapper;
using StockSense.Application.DTOs.PurchaseRequests;
using StockSense.Domain.Entities;

namespace StockSense.Application.Mappings;

public class PurchaseRequestMappingProfile : Profile
{
    public PurchaseRequestMappingProfile()
    {
        CreateMap<PurchaseRequest, PurchaseRequestResponseDto>()
            .ForMember(dest => dest.SupplierName, opt => opt.MapFrom(src => src.Supplier.Name))
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.PurchaseRequestItems));

        CreateMap<PurchaseRequestItem, PurchaseRequestItemDto>()
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
            .ForMember(dest => dest.ProductSKU, opt => opt.MapFrom(src => src.Product.SKU));
    }
}