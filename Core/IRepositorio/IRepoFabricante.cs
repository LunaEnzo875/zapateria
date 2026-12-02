using Core.Dto;
using Core.Entidades;
namespace Core.IRepositorio;

public interface IRepoFabricante
{
    IEnumerable<Fabricante> GetFabricante();
    Fabricante? DetalleFabricante(int idFabricante);
    void AltaFabricante(Fabricante fabricante);
}