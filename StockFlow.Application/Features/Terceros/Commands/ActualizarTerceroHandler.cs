using AutoMapper;
using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Application.Features.Terceros.Commands;

public class ActualizarTerceroHandler : IRequestHandler<ActualizarTerceroCommand, TerceroDto>
{
    private readonly ITerceroRepository _terceroRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ActualizarTerceroHandler(
        ITerceroRepository terceroRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _terceroRepository = terceroRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<TerceroDto> Handle(ActualizarTerceroCommand request, CancellationToken cancellationToken)
    {
        var tercero = await _terceroRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"No se encontró el tercero con id {request.Id}.");

        var documento = request.Documento.Trim();
        if (await _terceroRepository.ExistsByDocumentoAsync(documento, request.Id, cancellationToken))
            throw new ConflictException($"Ya existe otro tercero con el documento '{documento}'.");

        tercero.Documento = documento;
        tercero.Nombre = request.Nombre.Trim();
        tercero.Tipo = request.Tipo;
        tercero.FechaActualizacion = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<TerceroDto>(tercero);
    }
}

