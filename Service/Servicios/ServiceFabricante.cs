using Core.Dto;
using Core.Entidades;
using Core.IRepositorio;
using calzadosIService;

namespace ServiceZapatos;

public class ServiceFabricante : IFabricanteService
{
    readonly IRepoFabricante _repoFabricante;

    public ServiceFabricante(IRepoFabricante repoFabricante)
    {
        _repoFabricante = repoFabricante;
    }

    public Result<IEnumerable<Fabricante>> GetFabricante() => Result<IEnumerable<Fabricante>>.Ok(_repoFabricante.GetFabricante());

    public Result<Fabricante> DetalleFabricante(int idFabricante)
    {
        var fabricante = _repoFabricante.DetalleFabricante(idFabricante);
        return fabricante is null
            ? Result<Fabricante>.NotFound($"No se encontró el fabricante con id {idFabricante}")
            : Result<Fabricante>.Ok(fabricante);
    }

    public Result<Fabricante> AltaFabricante(Fabricante fabricante)
    {
        var nuevoFabricante = new Fabricante    
        {
            idFabricante = fabricante.idFabricante,
            NombreFab = fabricante.NombreFab,
        };

        _repoFabricante.AltaFabricante(nuevoFabricante);
        return Result<Fabricante>.Created(nuevoFabricante);
    }
}
