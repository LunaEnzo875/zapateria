using FluentValidation;

namespace Service.Validacion;

public class ValidadorColor : AbstractValidator<Core.Entidades.Color>
{
    public ValidadorColor()
    {
        RuleFor(x => x.nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio")
            .MinimumLength(3).WithMessage("El nombre de color debe tener minimo 3 caracteres")
            .MaximumLength(45).WithMessage("El nombre no puede tener más de 45 caracteres");
    }
}
