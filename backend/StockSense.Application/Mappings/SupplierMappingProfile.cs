using AutoMapper;
using StockSense.Application.DTOs.Suppliers;
using StockSense.Domain.Entities;

namespace StockSense.Application.Mappings;

public class SupplierMappingProfile : Profile
{
    public SupplierMappingProfile()
    {
        CreateMap<Supplier, SupplierResponseDto>()
            .ForMember(dest => dest.ProductCount, opt => opt.MapFrom(src => src.Products.Count));
    }
}