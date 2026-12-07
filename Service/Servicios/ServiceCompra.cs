using calzadosIService;
using Core.Dto;
using Core.Entidades;
using Core.IRepositorio;
using Service.Validacion;

namespace Service.Servicios;

public class ServiceCompra : ICompra
{
    private readonly IRepoCompra _repoCompra;
    private readonly IRepoCliente _repoCliente;
    private readonly IRepoZapatilla _repoZapatilla;
    private readonly ValidadorCompra _validadorCompra;

    public ServiceCompra(
        IRepoCompra repoCompra,
        IRepoCliente repoCliente,
        IRepoZapatilla repoZapatilla,
        ValidadorCompra validadorCompra)
    {
        _repoCompra = repoCompra;
        _repoCliente = repoCliente;
        _repoZapatilla = repoZapatilla;
        _validadorCompra = validadorCompra;
    }

    public Result<CompraDto> AltaCompra(CompraRequest request)
    {
        var validacion = _validadorCompra.Validate(request);
        if (!validacion.IsValid)
        {
            var errores = string.Join(", ", validacion.Errors.Select(e => e.ErrorMessage));
            return Result<CompraDto>.BadRequest($"Error de validación: {errores}");
        }

        if (!_repoCliente.ExisteDni(request.dni))
            return Result<CompraDto>.NotFound($"No se encontró el cliente con dni {request.dni}");

        var items = new List<DetalleCompra>();
        int total = 0;

        foreach (var item in request.items)
        {
            var zapatilla = _repoZapatilla.DetalleZapatilla(item.idZapatilla);
            if (zapatilla is null)
                return Result<CompraDto>.NotFound($"No se encontró la zapatilla con id {item.idZapatilla}");

            if (zapatilla.stock < item.cantidad)
                return Result<CompraDto>.Conflict($"Stock insuficiente para la zapatilla con id {item.idZapatilla}");

            total += zapatilla.preciounitario * item.cantidad;

            items.Add(new DetalleCompra
            {
                idModelo = zapatilla.idModelo,
                talle = zapatilla.talla,
                idZapatilla = zapatilla.idZapatilla,
                precioUnitario = zapatilla.preciounitario,
                cantidad = item.cantidad
            });
        }

        var compra = new Compra(request.dni, DateTime.Now);
        compra.numeroCompra = _repoCompra.AltaCompra(compra, items);

        return Result<CompraDto>.Created(new CompraDto
        {
            numeroCompra = compra.numeroCompra,
            dni = compra.dni,
            fechaHora = compra.fechaHora,
            total = total
        });
    }
}
