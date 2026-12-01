using AutoMapper;
using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Application.Features.Terceros.Commands;

public class CambiarEstadoTerceroHandler : IRequestHandler<CambiarEstadoTerceroCommand, TerceroDto>
{
    private readonly ITerceroRepository _terceroRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CambiarEstadoTerceroHandler(
        ITerceroRepository terceroRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _terceroRepository = terceroRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<TerceroDto> Handle(CambiarEstadoTerceroCommand request, CancellationToken cancellationToken)
    {
        var tercero = await _terceroRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"No se encontró el tercero con id {request.Id}.");

        tercero.Activo = request.Activo;
        tercero.FechaActualizacion = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<TerceroDto>(tercero);
    }
}

