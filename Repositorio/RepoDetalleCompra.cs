using Core.Dto;
using Core.Entidades;
using Core.IRepositorio;
using Core.IService;
using Dapper;
namespace ZapatosRepo;

public class RepoDetalleCompra : Repo, IRepoDetalleCompra
{
    private readonly IAdo _ado;

    public RepoDetalleCompra(IAdo _ado) : base(_ado)
    {
        this._ado = _ado;
    }

    private static readonly string _DetCompra = "SELECT * FROM DetalleCompra";
    public IEnumerable<DetalleCompraDto> GetDetalleCompra() => _conexion.Query<DetalleCompraDto>(_DetCompra);


    private static readonly string _detalleDetCompra = "SELECT * FROM DetalleCompra WHERE numeroCompra = @numeroCompra";
    public IEnumerable<DetalleCompra> DetalleDetCompra(int numeroCompra)
    {
        return _conexion.Query<DetalleCompra>(_detalleDetCompra, new { numeroCompra });
    }

}