using Core.Dto;
using Core.Entidades;

namespace calzadosIService;

public interface ICompra
{
    Result<CompraDto> AltaCompra(CompraRequest request);
}
