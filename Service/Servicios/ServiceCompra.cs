using calzadosIService;
using Core.Dto;
using Core.Entidades;
using Core.IRepositorio;
using Service.Validacion;
using FluentValidation;

namespace Service.Servicios;
public class ServiceCompra : ICompra
{
    readonly IRepoCompra repoCompra;
    readonly ValidadorCompra _validadorCompra;

    public ServiceCompra(IRepoCompra repoCompra, ValidadorCompra validadorCompra)
    {
        this.repoCompra = repoCompra;
        this._validadorCompra = validadorCompra;
    }
    private static CompraDto ToDto(Compra compra) => new CompraDto
    {
        idModelo = compra.idModelo,
        talle = compra.talle,
        idZapatilla = compra.idZapatilla,
        cantidad = compra.cantidad
    }; 

    public Result<CompraDto> AltaCompra(Compra detalleCompra)
    {

        var dto = ToDto(detalleCompra);

        var validacion = _validadorCompra.Validate(dto);
        if (!validacion.IsValid)
        {
            var errores = string.Join("; ", validacion.Errors.Select(e => e.ErrorMessage));
            return Result<CompraDto>.BadRequest(errores);
        }

        repoCompra.altaDetalleCompra(dto);
        return Result<CompraDto>.Created(dto);
    }
}
