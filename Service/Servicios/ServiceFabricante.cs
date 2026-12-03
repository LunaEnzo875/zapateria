using Core.Dto;
using Core.Entidades;
using Core.IRepositorio;
using calzadosIService;
using Service.Validacion;
using FluentValidation; 

namespace ServiceZapatos;

public class ServiceFabricante : IFabricanteService
{
    readonly IRepoFabricante _repoFabricante;
    readonly ValidadorFabricante _validadorFabricante;
    public ServiceFabricante(IRepoFabricante repoFabricante, ValidadorFabricante validadorFabricante)
    {
        _repoFabricante = repoFabricante;
        _validadorFabricante = validadorFabricante;
    }

    public Result<IEnumerable<Fabricante>> GetFabricante() => Result<IEnumerable<Fabricante>>.Ok(_repoFabricante.GetFabricante());

    public Result<Fabricante> DetalleFabricante(int idFabricante)
    {
        var fabricante = _repoFabricante.DetalleFabricante(idFabricante);
        return fabricante is null
            ? Result<Fabricante>.NotFound($"No se encontró el fabricante con id {idFabricante}")
            : Result<Fabricante>.Ok(fabricante);
    }

    public Result<Fabricante> AltaFabricante(Fabricante fabricante)
    {
        var validacion = _validadorFabricante.Validate(fabricante);
        if (!validacion.IsValid)
        {
            var errores = string.Join(", ", validacion.Errors.Select(e => e.ErrorMessage));
            return Result<Fabricante>.BadRequest($"Error de validación: {errores}");
        }

        _repoFabricante.AltaFabricante(fabricante);
        return Result<Fabricante>.Created(fabricante);
    }
}
