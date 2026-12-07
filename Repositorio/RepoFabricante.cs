using Core.Dto;
using Core.Entidades;
using Core.IRepositorio;
using Core.IService;
using Dapper;

namespace ZapatosRepo;

public class RepoFabricante : Repo, IRepoFabricante
{
    private readonly IAdo _ado;

    public RepoFabricante(IAdo _ado) : base(_ado)
    {
        this._ado = _ado;
    }

    private static readonly string _altaFabricante = @"INSERT INTO Fabricante (NombreFab)
    VALUES (@NombreFab);
    SELECT LAST_INSERT_ID();";

    public void AltaFabricante(Fabricante fabricante)
    {
        fabricante.idFabricante = _conexion.ExecuteScalar<int>(_altaFabricante, new { fabricante.NombreFab });
    }

    private static readonly string _detalleFabricante = "SELECT * FROM Fabricante WHERE idFabricante = @idFabricante";

    public Fabricante? DetalleFabricante(int idFabricante)
    {
        return _conexion.QueryFirstOrDefault<Fabricante>(_detalleFabricante, new { idFabricante });
    }

    private static readonly string _fabricante = "SELECT * FROM Fabricante";

    public IEnumerable<Fabricante> GetFabricante() => _conexion.Query<Fabricante>(_fabricante);
}