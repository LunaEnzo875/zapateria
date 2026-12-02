using Core.Dto;
using Core.Entidades;
namespace calzadosIService;

public interface IZapatillaService
{
    Result<IEnumerable<ZapatillaDto>> GetZapatilla();
    Result<ZapatillaDto> DetalleZapatilla(int idZapatilla);
    Result<ZapatillaDto> AltaZapatilla (Zapatilla zapatilla );
}