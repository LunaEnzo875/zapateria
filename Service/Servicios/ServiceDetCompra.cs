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

    public Result<DetalleCompraDto> AltaDetallleCompra(DetalleCompra detalleCompra)
    {
        var dto = new DetalleCompraDto
        {
            numeroCompra = detalleCompra.numeroCompra,
            idModelo = detalleCompra.idModelo,
            talle = detalleCompra.talle,
            idZapatilla = detalleCompra.idZapatilla,
            precioUnitario = detalleCompra.precioUnitario,
            cantidad = detalleCompra.cantidad,
        };

        var validacion = _validador.Validate(dto);
        if (!validacion.IsValid)
        {
            var errores = string.Join("; ", validacion.Errors.Select(e => e.ErrorMessage));
            return (Result<DetalleCompraDto>)(object)Result<DetalleCompraDto>.BadRequest(errores);
        }

        repoDetalleCompra.altaDetalleCompra(dto);
        return Result<DetalleCompraDto>.Created(dto);
    }

    public Result<IEnumerable<DetalleCompraDto>> GetDetallleCompra()
        => Result<IEnumerable<DetalleCompraDto>>.Ok(repoDetalleCompra.GetDetalleCompra());
}