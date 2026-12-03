using Core.Entidades;
using Core.Dto;
using Core.IRepositorio;
using calzadosIService;
using FluentValidation; 

namespace ServiceZapatos;

public class ServiceColor : IColorService
{
    readonly IRepoColor _IColor;
    public ServiceColor (IRepoColor IColor)
    {
        _IColor = IColor;
    }

    public Result<Color> AltaColor(Color color)
    {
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