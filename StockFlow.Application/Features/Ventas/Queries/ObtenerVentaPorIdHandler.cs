using AutoMapper;
using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Application.Features.Ventas.Queries;

public class ObtenerVentaPorIdHandler : IRequestHandler<ObtenerVentaPorIdQuery, VentaDto>
{
    private readonly IVentaRepository _ventaRepository;
    private readonly IMapper _mapper;

    public ObtenerVentaPorIdHandler(IVentaRepository ventaRepository, IMapper mapper)
    {
        _ventaRepository = ventaRepository;
        _mapper = mapper;
    }

    public async Task<VentaDto> Handle(ObtenerVentaPorIdQuery request, CancellationToken cancellationToken)
    {
        var venta = await _ventaRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"No se encontró la venta con id {request.Id}.");

        return _mapper.Map<VentaDto>(venta);
    }
}

