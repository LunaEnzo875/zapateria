using Core.Dto;
using Core.Entidades;
namespace calzadosIService;

public interface IColorService
{
    Result<IEnumerable<Color>> GetColor();
    Result<Color> DetalleColor(int idColor);
    Result<Color> AltaColor(Color color);
}