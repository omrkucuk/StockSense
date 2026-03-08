using AutoMapper;
using StockSense.Application.DTOs.Warehouses;
using StockSense.Domain.Entities;

namespace StockSense.Application.Mappings;

public class WarehouseMappingProfile : Profile
{
    public WarehouseMappingProfile()
    {
        CreateMap<Warehouse, WarehouseResponseDto>()
            .ForMember(dest => dest.TotalProducts,
                opt => opt.MapFrom(src => src.StockLevels.Count))
            .ForMember(dest => dest.TotalStockValue,
                opt => opt.MapFrom(src => src.StockLevels
                    .Sum(sl => sl.CurrentQuantity * sl.Product.UnitPrice)));
    }
}