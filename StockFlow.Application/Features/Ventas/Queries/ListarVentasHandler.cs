using AutoMapper;
using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;

namespace StockFlow.Application.Features.Ventas.Queries;

public class ListarVentasHandler : IRequestHandler<ListarVentasQuery, IReadOnlyList<VentaDto>>
{
    private readonly IVentaRepository _ventaRepository;
    private readonly IMapper _mapper;

    public ListarVentasHandler(IVentaRepository ventaRepository, IMapper mapper)
    {
        _ventaRepository = ventaRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<VentaDto>> Handle(ListarVentasQuery request, CancellationToken cancellationToken)
    {
        var ventas = await _ventaRepository.ListAsync(request.Estado, request.ClienteId, cancellationToken);
        return _mapper.Map<IReadOnlyList<VentaDto>>(ventas);
    }
}

