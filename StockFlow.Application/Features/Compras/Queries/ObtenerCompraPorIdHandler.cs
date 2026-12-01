using AutoMapper;
using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Application.Features.Compras.Queries;

public class ObtenerCompraPorIdHandler : IRequestHandler<ObtenerCompraPorIdQuery, CompraDto>
{
    private readonly ICompraRepository _compraRepository;
    private readonly IMapper _mapper;

    public ObtenerCompraPorIdHandler(ICompraRepository compraRepository, IMapper mapper)
    {
        _compraRepository = compraRepository;
        _mapper = mapper;
    }

    public async Task<CompraDto> Handle(ObtenerCompraPorIdQuery request, CancellationToken cancellationToken)
    {
        var compra = await _compraRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"No se encontró la compra con id {request.Id}.");

        return _mapper.Map<CompraDto>(compra);
    }
}

