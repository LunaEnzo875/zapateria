using Core.IRepositorio;
using Core.IService;
using Core.Entidades;
using Service.Validacion;

namespace ServiceZapatos;

public class ServicePais : IPais
{
    private readonly IRepoPais _repositorioPais;
    private readonly ValidacionPais _validadorPais;

    public ServicePais(IRepoPais repoPais, ValidacionPais validadorPais)
    {
        _repositorioPais = repoPais;
        _validadorPais = validadorPais;
    }

    public Result<IEnumerable<Pais>> GetPais() => Result<IEnumerable<Pais>>.Ok(_repositorioPais.GetPaises());

    public Result<Pais> DetallePais(int idPais)
    {
        var pais = _repositorioPais.DetallePais(idPais);
        return pais is null
            ? Result<Pais>.NotFound($"No se encontró el país con id {idPais}")
            : Result<Pais>.Ok(pais);
    }

    public Result<Pais> AltaPais(Pais pais)
    {
        var validacion = _validadorPais.Validate(pais);
        if (!validacion.IsValid)
        {
            var errores = string.Join(", ", validacion.Errors.Select(e => e.ErrorMessage));
            return Result<Pais>.BadRequest($"Error de validación: {errores}");
        }

        var paisCreado = _repositorioPais.AltaPais(pais);
        return Result<Pais>.Created(paisCreado ?? pais);
    }
}
