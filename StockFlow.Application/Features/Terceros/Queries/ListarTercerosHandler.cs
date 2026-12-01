using AutoMapper;
using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;

namespace StockFlow.Application.Features.Terceros.Queries;

public class ListarTercerosHandler : IRequestHandler<ListarTercerosQuery, IReadOnlyList<TerceroDto>>
{
    private readonly ITerceroRepository _terceroRepository;
    private readonly IMapper _mapper;

    public ListarTercerosHandler(ITerceroRepository terceroRepository, IMapper mapper)
    {
        _terceroRepository = terceroRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<TerceroDto>> Handle(ListarTercerosQuery request, CancellationToken cancellationToken)
    {
        var terceros = await _terceroRepository.ListAsync(
            request.Busqueda,
            request.Tipo,
            request.SoloActivos,
            cancellationToken);

        return _mapper.Map<IReadOnlyList<TerceroDto>>(terceros);
    }
}

