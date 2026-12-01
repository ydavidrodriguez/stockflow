using AutoMapper;
using StockFlow.Application.DTOs;
using StockFlow.Domain.Entities;

namespace StockFlow.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Producto, ProductoDto>();

        CreateMap<Tercero, TerceroDto>()
            .ForMember(d => d.Tipo, o => o.MapFrom(s => s.Tipo.ToString()));

        CreateMap<CompraDetalle, CompraDetalleDto>()
            .ForMember(d => d.ProductoSku, o => o.MapFrom(s => s.Producto != null ? s.Producto.Sku : string.Empty))
            .ForMember(d => d.ProductoNombre, o => o.MapFrom(s => s.Producto != null ? s.Producto.Nombre : string.Empty));

        CreateMap<Compra, CompraDto>()
            .ForMember(d => d.Estado, o => o.MapFrom(s => s.Estado.ToString()))
            .ForMember(d => d.ProveedorNombre, o => o.MapFrom(s => s.Proveedor != null ? s.Proveedor.Nombre : string.Empty));

        CreateMap<VentaDetalle, VentaDetalleDto>()
            .ForMember(d => d.ProductoSku, o => o.MapFrom(s => s.Producto != null ? s.Producto.Sku : string.Empty))
            .ForMember(d => d.ProductoNombre, o => o.MapFrom(s => s.Producto != null ? s.Producto.Nombre : string.Empty));

        CreateMap<Venta, VentaDto>()
            .ForMember(d => d.Estado, o => o.MapFrom(s => s.Estado.ToString()))
            .ForMember(d => d.ClienteNombre, o => o.MapFrom(s => s.Cliente != null ? s.Cliente.Nombre : string.Empty));

        CreateMap<MovimientoInventario, MovimientoInventarioDto>()
            .ForMember(d => d.TipoMovimiento, o => o.MapFrom(s => s.TipoMovimiento.ToString()))
            .ForMember(d => d.DocumentoTipo, o => o.MapFrom(s => s.DocumentoTipo.ToString()))
            .ForMember(d => d.ProductoSku, o => o.MapFrom(s => s.Producto != null ? s.Producto.Sku : string.Empty))
            .ForMember(d => d.ProductoNombre, o => o.MapFrom(s => s.Producto != null ? s.Producto.Nombre : string.Empty));
    }
}
