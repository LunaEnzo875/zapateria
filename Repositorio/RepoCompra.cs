using Core.Dto;
using Core.Entidades;
using Core.IRepositorio;
using Core.IService;
using Dapper;
namespace ZapatosRepo;

public class RepoCompra : Repo,IRepoCompra
{
    private readonly IAdo ado;

    public RepoCompra (IAdo ado) : base (ado)
    {
        this.ado = ado;
    }
    public void altaDetalleCompra(CompraDto detalleCompra)
    {
        const string query = @"INSERT INTO DetalleCompra (idModelo, talle, idZapatilla , cantidad)
        VALUES (@idModelo, @talle, @idZapatilla, @cantidad);";

        _conexion.Execute(query, new
        {
            detalleCompra.idModelo,
            detalleCompra.talle,
            detalleCompra.idZapatilla,
            detalleCompra.cantidad,
        });
    }
}
