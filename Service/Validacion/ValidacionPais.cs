using FluentValidation;
using Core.Entidades;

namespace Service.Validacion;

public class ValidacionPais : AbstractValidator<Pais>
{
    public ValidacionPais()
    {
        RuleFor(z => z.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio")
            .MinimumLength(3).WithMessage("El nombre debe tener al menos 3 caracteres.")
            .MaximumLength(45).WithMessage("El nombre no puede tener más de 45 caracteres");
    }
}
