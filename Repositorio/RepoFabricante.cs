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

    private static readonly string _altaFabricante = @"INSERT INTO Fabricante (idFabricante, NombreFab)
    VALUES (@idFabricante, @NombreFab);";

    public void AltaFabricante(Fabricante fabricante)
    {
        _conexion.Execute(_altaFabricante, new { fabricante.idFabricante, fabricante.NombreFab });
    }

    private static readonly string _detalleFabricante = "SELECT * FROM Fabricante WHERE idFabricante = @idFabricante";

    public Fabricante? DetalleFabricante(int idFabricante)
    {
        return _conexion.QueryFirstOrDefault<Fabricante>(_detalleFabricante, new { idFabricante });
    }

    private static readonly string _fabricante = "SELECT * FROM Fabricante";

    public IEnumerable<Fabricante> GetFabricante() => _conexion.Query<Fabricante>(_fabricante);
}