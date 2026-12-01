using AutoMapper;
using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Application.Features.Terceros.Queries;

public class ObtenerTerceroPorIdHandler : IRequestHandler<ObtenerTerceroPorIdQuery, TerceroDto>
{
    private readonly ITerceroRepository _terceroRepository;
    private readonly IMapper _mapper;

    public ObtenerTerceroPorIdHandler(ITerceroRepository terceroRepository, IMapper mapper)
    {
        _terceroRepository = terceroRepository;
        _mapper = mapper;
    }

    public async Task<TerceroDto> Handle(ObtenerTerceroPorIdQuery request, CancellationToken cancellationToken)
    {
        var tercero = await _terceroRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"No se encontró el tercero con id {request.Id}.");

        return _mapper.Map<TerceroDto>(tercero);
    }
}

