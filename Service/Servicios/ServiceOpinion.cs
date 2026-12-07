using calzadosIService;
using Core.Dto;
using Core.Entidades;
using Core.IRepositorio;
using FluentValidation;
using Service.Validacion;

namespace ServiceZapatos;

public class ServiceOpinion : IOpinionService
{
    private readonly IRepoOpinion _repoOpinion;
    private readonly ValidadorOpinion _validadorOpinion;

    public ServiceOpinion(IRepoOpinion repoOpinion, ValidadorOpinion validadorOpinion)
    {
        _repoOpinion = repoOpinion;
        _validadorOpinion = validadorOpinion;
    }

    public Result<IEnumerable<OpinionDto>> GetOpinion() => Result<IEnumerable<OpinionDto>>.Ok(_repoOpinion.GetOpinion());

    public Result<Opinion> AltaOpinion(Opinion opinion)
    {
        var validacion = _validadorOpinion.Validate(opinion);
        if (!validacion.IsValid)
        {
            var errores = string.Join(", ", validacion.Errors.Select(e => e.ErrorMessage));
            return Result<Opinion>.UnprocessableEntity($"Error de validación: {errores}");
        }

        if (!_repoOpinion.ExisteModelo(opinion.idModelo))
            return Result<Opinion>.NotFound($"No se encontró el modelo con id {opinion.idModelo}");

        if (!_repoOpinion.ExisteCliente(opinion.dni))
            return Result<Opinion>.NotFound($"No se encontró el cliente con DNI {opinion.dni}");

        if (!_repoOpinion.ClienteComproModelo(opinion.dni, opinion.idModelo))
            return Result<Opinion>.Forbidden("El cliente no compró zapatillas de este modelo");

        if (_repoOpinion.ExisteOpinion(opinion.idModelo, opinion.fechaHora, opinion.dni))
            return Result<Opinion>.Conflict("Ya existe una opinión con esa clave");

        _repoOpinion.AltaOpinion(opinion);
        return Result<Opinion>.Created(opinion);
    }
}
