using FluentValidation;
using Core.Entidades;

namespace Service.Validacion;

public class ValidadorFabricante : AbstractValidator<Fabricante>
{
    public ValidadorFabricante()
    {
        RuleFor(x => x.NombreFab)
            .NotEmpty().WithMessage("El nombre es obligatorio")
            .MaximumLength(45).WithMessage("El nombre no puede tener más de 45 caracteres");
    }
}
