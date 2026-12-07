using Core.Entidades;
using Core.IRepositorio;
using calzadosIService;
using Service.Validacion;

namespace ServiceZapatos;

public class ServiceColor : IColorService
{
    readonly IRepoColor _IColor;
    readonly ValidadorColor _validadorColor;

    public ServiceColor(IRepoColor IColor, ValidadorColor validadorColor)
    {
        _IColor = IColor;
        _validadorColor = validadorColor;
    }

    public Result<Color> AltaColor(Color color)
    {
        var validacion = _validadorColor.Validate(color);
        if (!validacion.IsValid)
        {
            var errores = string.Join(", ", validacion.Errors.Select(e => e.ErrorMessage));
            return Result<Color>.BadRequest($"Error de validación: {errores}");
        }

        _IColor.AltaColor(color);
        return Result<Color>.Created(color);
    }

    public Result<IEnumerable<Color>> GetColor() => Result<IEnumerable<Color>>.Ok(_IColor.GetColor());

    public Result<Color> DetalleColor(int idColor)
    {
        var color = _IColor.DetalleColor(idColor);
        return color is null
            ? Result<Color>.NotFound($"No se encontró el color con id {idColor}")
            : Result<Color>.Ok(color);
    }
}
