using Core.Entidades;
using Core.IRepositorio;
using Core.IService;
using Dapper;
using ZapatosRepo;

namespace Repositorio;

public class RepoZapatilla : Repo, IRepoZapatilla
{
    public RepoZapatilla(IAdo ado) : base(ado) { }

    private static readonly string _Zapatilla = "SELECT * FROM Zapatilla";
    public IEnumerable<Zapatilla> GetZapatillas() => _conexion.Query<Zapatilla>(_Zapatilla);

    private static readonly string _queryDetalleZapatilla =
        @"SELECT * FROM Zapatilla WHERE idZapatilla = @idZapatilla";
    public Zapatilla? DetalleZapatilla(int idZapatilla)
    {
        return _conexion.QueryFirstOrDefault<Zapatilla>(_queryDetalleZapatilla, new { idZapatilla });
    }

    private static readonly string _queryAltaZapatilla = @"
        INSERT INTO Zapatilla (idModelo, talla, stock, nombre, preciounitario)
        VALUES (@idModelo, @talla, @stock, @nombre, @preciounitario);
        SELECT LAST_INSERT_ID();";

    public Zapatilla? AltaZapatilla(Zapatilla zapatilla)
    {
        zapatilla.idZapatilla = _conexion.ExecuteScalar<int>(_queryAltaZapatilla, new
        {
            zapatilla.idModelo,
            zapatilla.talla,
            zapatilla.stock,
            zapatilla.nombre,
            zapatilla.preciounitario
        });
        return DetalleZapatilla(zapatilla.idZapatilla);
    }
}
