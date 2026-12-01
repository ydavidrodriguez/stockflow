using AutoMapper;
using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;

namespace StockFlow.Application.Features.Kardex.Queries;

public class ListarKardexHandler : IRequestHandler<ListarKardexQuery, IReadOnlyList<MovimientoInventarioDto>>
{
    private readonly IKardexRepository _kardexRepository;
    private readonly IMapper _mapper;

    public ListarKardexHandler(IKardexRepository kardexRepository, IMapper mapper)
    {
        _kardexRepository = kardexRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<MovimientoInventarioDto>> Handle(ListarKardexQuery request, CancellationToken cancellationToken)
    {
        var movimientos = await _kardexRepository.ListAsync(
            request.ProductoId,
            request.Desde,
            request.Hasta,
            request.Tipo,
            cancellationToken);

        return _mapper.Map<IReadOnlyList<MovimientoInventarioDto>>(movimientos);
    }
}

