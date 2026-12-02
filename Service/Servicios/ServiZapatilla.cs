using Core.IRepositorio;
using Core.Dto;
using Core.IService;
using Core.Entidades;
using calzadosIService;

namespace ServiceZapatos;

public class ServiceZapatilla : IZapatillaService
{
    public readonly IRepoZapatilla _repositorioZapatilla;

    public ServiceZapatilla(IRepoZapatilla repoZapatilla)
    {
        _repositorioZapatilla = repoZapatilla;
    }

    private static ZapatillaDto ToDto(Zapatilla z) => new ZapatillaDto
    {
        idModelo = z.idModelo,
        nombre = z.nombre,
        stock = z.stock
    };

    public Result<IEnumerable<ZapatillaDto>> GetZapatilla() => Result<IEnumerable<ZapatillaDto>>.Ok(_repositorioZapatilla.GetZapatillas().Select(ToDto));

   public Result<ZapatillaDto> DetalleZapatilla(int idZapatilla)
    {
        var zapatilla = _repositorioZapatilla.DetalleZapatilla(idZapatilla);
        return zapatilla is null
            ? Result<ZapatillaDto>.NotFound($"No se encontró la zapatilla con id {idZapatilla}")
            : Result<ZapatillaDto>.Ok(ToDto(zapatilla));
    }

    public Result<ZapatillaDto> AltaZapatilla(Zapatilla zapatilla)
    {
        _repositorioZapatilla.AltaZapatilla(zapatilla);
        return Result<ZapatillaDto>.Created(ToDto(zapatilla));
    }



}