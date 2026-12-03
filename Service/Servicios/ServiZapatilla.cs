using Core.IRepositorio;
using Core.Dto;
using Core.IService;
using Core.Entidades;
using calzadosIService;
using Service.Validacion;
using FluentValidation; 

namespace ServiceZapatos;

public class ServiceZapatilla : IZapatillaService
{
    public readonly IRepoZapatilla _repositorioZapatilla;
    public readonly ValidadorZapatilla _validadorZapatilla;

    public ServiceZapatilla(IRepoZapatilla repoZapatilla, ValidadorZapatilla validadorZapatilla)
    {
        _repositorioZapatilla = repoZapatilla;
        _validadorZapatilla = validadorZapatilla;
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
        var dto = ToDto(zapatilla);
        var validacion = _validadorZapatilla.Validate(dto);
        if (!validacion.IsValid)
        {
            var errores = string.Join(", ", validacion.Errors.Select(e => e.ErrorMessage));
            return Result<ZapatillaDto>.BadRequest($"Error de validación: {errores}");
        }
        _repositorioZapatilla.AltaZapatilla(zapatilla);
        return Result<ZapatillaDto>.Created(ToDto(zapatilla));
    }



}