using Core.IRepositorio;
using Core.Dto;
using Core.Entidades;
using calzadosIService;
using Service.Validacion;

namespace ServiceZapatos;

public class ServiceZapatilla : IZapatillaService
{
    private readonly IRepoZapatilla _repositorioZapatilla;
    private readonly IRepoModelo _repoModelo;
    private readonly ValidadorZapatilla _validadorZapatilla;

    public ServiceZapatilla(
        IRepoZapatilla repoZapatilla,
        IRepoModelo repoModelo,
        ValidadorZapatilla validadorZapatilla)
    {
        _repositorioZapatilla = repoZapatilla;
        _repoModelo = repoModelo;
        _validadorZapatilla = validadorZapatilla;
    }

    private static ZapatillaDto ToDto(Zapatilla z) => new ZapatillaDto
    {
        idZapatilla = z.idZapatilla,
        idModelo = z.idModelo,
        talla = z.talla,
        nombre = z.nombre,
        stock = z.stock,
        preciounitario = z.preciounitario
    };

    public Result<IEnumerable<ZapatillaDto>> GetZapatilla() =>
        Result<IEnumerable<ZapatillaDto>>.Ok(_repositorioZapatilla.GetZapatillas().Select(ToDto));

    public Result<ZapatillaDto> DetalleZapatilla(int idZapatilla)
    {
        var zapatilla = _repositorioZapatilla.DetalleZapatilla(idZapatilla);
        return zapatilla is null
            ? Result<ZapatillaDto>.NotFound($"No se encontró la zapatilla con id {idZapatilla}")
            : Result<ZapatillaDto>.Ok(ToDto(zapatilla));
    }

    public Result<ZapatillaDto> AltaZapatilla(Zapatilla zapatilla)
    {
        var dto = ToDto(zapatilla);
        var validacion = _validadorZapatilla.Validate(dto);
        if (!validacion.IsValid)
        {
            var errores = string.Join(", ", validacion.Errors.Select(e => e.ErrorMessage));
            return Result<ZapatillaDto>.BadRequest($"Error de validación: {errores}");
        }

        if (_repoModelo.DetalleModelo(zapatilla.idModelo) is null)
            return Result<ZapatillaDto>.NotFound($"No se encontró el modelo con id {zapatilla.idModelo}");

        var creada = _repositorioZapatilla.AltaZapatilla(zapatilla);
        return Result<ZapatillaDto>.Created(ToDto(creada ?? zapatilla));
    }
}
