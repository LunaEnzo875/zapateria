using FluentValidation;
using Core.Entidades;

namespace Service.Validacion;

public class ValidadorOpinion : AbstractValidator<Opinion>
{
    public ValidadorOpinion()
    {
        RuleFor(o => o.puntaje)
            .InclusiveBetween(0, 5).WithMessage("La nota debe estar entre 0 y 5");

        RuleFor(o => o.descripcion)
            .MaximumLength(45).WithMessage("La descripción no puede superar los 45 caracteres");
    }
}
