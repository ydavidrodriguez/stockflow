using AutoMapper;
using MediatR;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;

namespace StockFlow.Application.Features.Compras.Queries;

public class ListarComprasHandler : IRequestHandler<ListarComprasQuery, IReadOnlyList<CompraDto>>
{
    private readonly ICompraRepository _compraRepository;
    private readonly IMapper _mapper;

    public ListarComprasHandler(ICompraRepository compraRepository, IMapper mapper)
    {
        _compraRepository = compraRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<CompraDto>> Handle(ListarComprasQuery request, CancellationToken cancellationToken)
    {
        var compras = await _compraRepository.ListAsync(request.Estado, request.ProveedorId, cancellationToken);
        return _mapper.Map<IReadOnlyList<CompraDto>>(compras);
    }
}

