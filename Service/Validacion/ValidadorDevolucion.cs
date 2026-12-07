using FluentValidation;
using Core.Dto;

namespace Service.Validacion;

public class ValidadorDevolucion : AbstractValidator<DevolucionDto>
{
    public ValidadorDevolucion()
    {
        RuleFor(x => x.fechaHora)
            .NotEmpty().WithMessage("La fecha es obligatoria")
            .LessThanOrEqualTo(DateTime.Now).WithMessage("La fecha no puede ser futura");
    }
}
