using AutoMapper;
using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Application.Features.Productos.Queries;

public class ObtenerProductoPorIdHandler : IRequestHandler<ObtenerProductoPorIdQuery, ProductoDto>
{
    private readonly IProductoRepository _productoRepository;
    private readonly IMapper _mapper;

    public ObtenerProductoPorIdHandler(IProductoRepository productoRepository, IMapper mapper)
    {
        _productoRepository = productoRepository;
        _mapper = mapper;
    }

    public async Task<ProductoDto> Handle(ObtenerProductoPorIdQuery request, CancellationToken cancellationToken)
    {
        var producto = await _productoRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"No se encontró el producto con id {request.Id}.");

        return _mapper.Map<ProductoDto>(producto);
    }
}

