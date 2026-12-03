using Core.IRepositorio;
using Core.Dto;
using Core.IService;
using Core.Entidades;
using calzadosIService;
using FluentValidation; 
using Service.Validacion;
namespace ServiceZapatos;

public class ServiDevolucion : IDevolucionService
{
    public readonly IRepoDevolucion _repoDevolucion;
    public readonly ValidadorDevolucion _validadorDevolucion;

    public ServiDevolucion(IRepoDevolucion repoDevolucion, ValidadorDevolucion validadorDevolucion)
    {
        _repoDevolucion = repoDevolucion;
        _validadorDevolucion = validadorDevolucion;
    }
    public DevolucionDto ToDto(Devolucion D) => new DevolucionDto
    {
        idDevolucion = D.idDevolucion,
        fechaHora = D.fechaHora,
        idRazon = D.idRazon
    };

    public Result<IEnumerable<DevolucionDto>> GetDevolucion() => Result<IEnumerable<DevolucionDto>>.Ok(_repoDevolucion.GetDevolucion());

    public Result<DevolucionDto> DetalleDevolucion(int idDevolucion)
    {
        var devolucion = _repoDevolucion.DetalleDevolucion(idDevolucion);
        return devolucion is null
            ? Result<DevolucionDto>.NotFound($"No se encontró la devolución con id {idDevolucion}")
            : Result<DevolucionDto>.Ok(ToDto(devolucion));
    }

    public Result<DevolucionDto> AltaDevolucion(Devolucion devolucion)
    {
        var dto = ToDto(devolucion);
        var validacion = _validadorDevolucion.Validate(dto);
        if (!validacion.IsValid)
        {
            var errores = string.Join(", ", validacion.Errors.Select(e => e.ErrorMessage));
            return Result<DevolucionDto>.BadRequest($"Error de validación: {errores}");
        }

        _repoDevolucion.AltaDevolucion(devolucion);
        return Result<DevolucionDto>.Created(ToDto(devolucion));
    }

   
}
