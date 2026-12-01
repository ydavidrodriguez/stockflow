using AutoMapper;
using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;

namespace StockFlow.Application.Features.Productos.Queries;

public class ListarProductosHandler : IRequestHandler<ListarProductosQuery, IReadOnlyList<ProductoDto>>
{
    private readonly IProductoRepository _productoRepository;
    private readonly IMapper _mapper;

    public ListarProductosHandler(IProductoRepository productoRepository, IMapper mapper)
    {
        _productoRepository = productoRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<ProductoDto>> Handle(ListarProductosQuery request, CancellationToken cancellationToken)
    {
        var productos = await _productoRepository.ListAsync(request.Busqueda, request.SoloActivos, cancellationToken);
        return _mapper.Map<IReadOnlyList<ProductoDto>>(productos);
    }
}

