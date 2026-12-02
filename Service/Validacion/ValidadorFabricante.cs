using FluentValidation;
using Core.Entidades;
using Core.IRepositorio;

namespace Service.Validacion;
public class ValidadorFabricante : AbstractValidator<Fabricante>
{
    private readonly IRepoFabricante _repositorioFabricante;
    public ValidadorFabricante(IRepoFabricante repositorioFabricante)
    {
        _repositorioFabricante = repositorioFabricante;

        RuleFor(x => x.NombreFab)
            .NotEmpty().WithMessage("El nombre es obligatorio")
            .MaximumLength(50).WithMessage("El nombre no puede tener más de 50 caracteres");
        
        RuleFor(x => x.idFabricante)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0).WithMessage("El idFabricante debe ser mayor que 0")
            .Must(idFabricante => _repositorioFabricante.DetalleFabricante(idFabricante) is null)
            .WithMessage("El idFabricante ya existe en la base de datos");
    } 
}
