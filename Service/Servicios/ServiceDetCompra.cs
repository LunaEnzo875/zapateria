using calzadosIService;
using Core.Dto;
using Core.Entidades;
using Core.IRepositorio;
using FluentValidation;

namespace ServiceZapatos;

public class ServiceDetCom : IDetallleCompraService
{
    readonly IRepoDetalleCompra repoDetalleCompra;
    readonly IValidator<DetalleCompraDto> _validador;

    public ServiceDetCom(IRepoDetalleCompra repoDetalleCompra, IValidator<DetalleCompraDto> validador)
    {
        this.repoDetalleCompra = repoDetalleCompra;
        _validador = validador;
    }

    public Result<IEnumerable<DetalleCompraDto>> GetDetallleCompra()
    => Result<IEnumerable<DetalleCompraDto>>.Ok(repoDetalleCompra.GetDetalleCompra());

    public Result<DetalleCompraDto> DetCompra(int numeroCompra)
    {
        var detalleCompra = repoDetalleCompra.DetalleDetCompra(numeroCompra);
        if (detalleCompra is null)
        return Result<DetalleCompraDto>.NotFound($"No se encontró el detalle de compra");
        return Result<DetalleCompraDto>.Ok();  
    }

    
}