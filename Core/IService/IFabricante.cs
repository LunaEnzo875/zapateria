using Core.Dto;
using Core.Entidades;

namespace calzadosIService;

public interface IFabricanteService
{
    Result<IEnumerable<Fabricante>> GetFabricante();
    Result<Fabricante> DetalleFabricante(int idFabricante);
    Result<Fabricante> AltaFabricante(Fabricante fabricante);
}
