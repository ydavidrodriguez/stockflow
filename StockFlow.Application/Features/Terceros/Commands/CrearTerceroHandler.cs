using AutoMapper;
using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Application.Features.Terceros.Commands;

public class CrearTerceroHandler : IRequestHandler<CrearTerceroCommand, TerceroDto>
{
    private readonly ITerceroRepository _terceroRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CrearTerceroHandler(
        ITerceroRepository terceroRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _terceroRepository = terceroRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<TerceroDto> Handle(CrearTerceroCommand request, CancellationToken cancellationToken)
    {
        var documento = request.Documento.Trim();
        if (await _terceroRepository.ExistsByDocumentoAsync(documento, null, cancellationToken))
            throw new ConflictException($"Ya existe un tercero con el documento '{documento}'.");

        var tercero = new Tercero
        {
            Id = Guid.NewGuid(),
            Documento = documento,
            Nombre = request.Nombre.Trim(),
            Tipo = request.Tipo,
            Activo = true,
            FechaCreacion = DateTime.UtcNow
        };

        await _terceroRepository.AddAsync(tercero, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<TerceroDto>(tercero);
    }
}

