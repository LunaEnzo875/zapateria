using Core.Entidades;
namespace Core.IRepositorio;

public interface IRepoColor
{
    IEnumerable<Color> GetColor();
    Color? DetalleColor(int idColor);
    
    void AltaColor(Color color);
}