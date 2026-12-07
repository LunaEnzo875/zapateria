using Core.Entidades;
using Core.IRepositorio;
using Core.IService;
using Dapper;

namespace ZapatosRepo;

public class RepoCompra : Repo, IRepoCompra
{
    public RepoCompra(IAdo ado) : base(ado) { }

    public int AltaCompra(Compra compra, IEnumerable<DetalleCompra> items)
    {
        _conexion.Open();
        using var transaccion = _conexion.BeginTransaction();

        const string altaCabecera = @"
            INSERT INTO Compra (dni, fechaHora)
            VALUES (@dni, @fechaHora);
            SELECT LAST_INSERT_ID();";

        int numeroCompra = _conexion.ExecuteScalar<int>(
            altaCabecera,
            new { compra.dni, compra.fechaHora },
            transaccion);

        const string altaDetalle = @"
            INSERT INTO DetalleCompra (numeroCompra, idModelo, talle, idZapatilla, precioUnitario, cantidad)
            VALUES (@numeroCompra, @idModelo, @talle, @idZapatilla, @precioUnitario, @cantidad);";

        const string descontarStock = @"
            UPDATE Zapatilla SET stock = stock - @cantidad WHERE idZapatilla = @idZapatilla;";

        foreach (var item in items)
        {
            _conexion.Execute(altaDetalle, new
            {
                numeroCompra,
                item.idModelo,
                item.talle,
                item.idZapatilla,
                item.precioUnitario,
                item.cantidad
            }, transaccion);

            _conexion.Execute(descontarStock, new { item.idZapatilla, item.cantidad }, transaccion);
        }

        transaccion.Commit();
        return numeroCompra;
    }
}
