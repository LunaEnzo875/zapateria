using Core.Entidades;
using Core.Dto;
using Core.IService;
using Core.IRepositorio;
using Service.Validacion;
using FluentValidation; 

namespace Service;

public class ServiceDevolucion : IDevolucionService
{
    readonly IRepoDevolucion _repoDevol;
    readonly ValidadorDevolucion _validadorDevolucion;
    public ServiceDevolucion (IRepoDevolucion _repoDevol, ValidadorDevolucion validadorDevolucion)
    {
        this._repoDevol = _repoDevol;
        this._validadorDevolucion = validadorDevolucion;
    }
    public DevolucionDto ToDto(Devolucion D) => new DevolucionDto
    {
        idDevolucion = D.idDevolucion,
        fechaHora = D.fechaHora,
        idRazon = D.idRazon
    };
    

    public Result<IEnumerable<DevolucionDto>> GetDevolucion() => Result<IEnumerable<DevolucionDto>>.Ok(_repoDevol.GetDevolucion());

    public Result<DevolucionDto> DetalleDevolucion(int idDevolucion)
    {
        var devolucion = _repoDevol.DetalleDevolucion(idDevolucion);
        return devolucion is null
            ? Result<DevolucionDto>.NotFound($"No se encontró la devolución con id {idDevolucion}")
            : Result<DevolucionDto>.Ok(ToDto(devolucion));
    }

    public Result<DevolucionDto> AltaDevolucion(Devolucion razonDevolucion)
    {
        var dto = ToDto(razonDevolucion);
        var validacion = _validadorDevolucion.Validate(dto);
        if (!validacion.IsValid)
        {
            var errores = string.Join(", ", validacion.Errors.Select(e => e.ErrorMessage));
            return Result<DevolucionDto>.BadRequest($"Error de validación: {errores}");
        }

        _repoDevol.AltaDevolucion(razonDevolucion);
        return Result<DevolucionDto>.Created(ToDto(razonDevolucion));
    }
}

