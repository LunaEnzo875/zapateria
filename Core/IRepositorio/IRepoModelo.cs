using Core.Dto;
using Core.Entidades;
namespace Core.IRepositorio;

public interface IRepoModelo
{
    IEnumerable<ModeloDto> GetModelo();
    ModeloDto? DetalleModelo(int idModelo);
    void AltaModelo(ModeloDto modelo);
    int ContarRanking(int? fabricanteId, string? pais, int minOpiniones);
    IEnumerable<RankingModeloDto> RankingModelo(int? fabricanteId, string? pais, int minOpiniones, string orden, int limit, int offset);
}