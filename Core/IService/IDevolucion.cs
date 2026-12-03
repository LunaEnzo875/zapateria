using Core.Entidades;
using Core.Dto;
namespace Core.IService;

public interface IDevolucionService
{
    Result<IEnumerable<DevolucionDto>> GetDevolucion();
    Result<DevolucionDto> DetalleDevolucion(int idDevolucion);
    Result<DevolucionDto> AltaDevolucion(Devolucion razonDevolucion);
}
