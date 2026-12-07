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
     private static DetalleCompraDto ToDto(DetalleCompra d) => new DetalleCompraDto
    {
        numeroCompra = d.numeroCompra,
        idModelo = d.idModelo,
        talle = d.talle,
        idZapatilla = d.idZapatilla,
        precioUnitario = d.precioUnitario,
        cantidad = d.cantidad
    };

    public Result<IEnumerable<DetalleCompraDto>> GetDetallleCompra()
    => Result<IEnumerable<DetalleCompraDto>>.Ok(repoDetalleCompra.GetDetalleCompra());

    public Result<IEnumerable<DetalleCompraDto>> DetCompra(int numeroCompra)
    {
        var detalle = repoDetalleCompra.DetalleDetCompra(numeroCompra).ToList();
        if (detalle.Count == 0)
            return Result<IEnumerable<DetalleCompraDto>>.NotFound($"No se encontraron ítems para la compra {numeroCompra}");

        return Result<IEnumerable<DetalleCompraDto>>.Ok(detalle.Select(ToDto));
    }
    
}