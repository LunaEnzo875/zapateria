using FluentValidation;
using Core.Dto;

namespace Service.Validacion;

public class ValidadorZapatilla : AbstractValidator<ZapatillaDto>
{
    public ValidadorZapatilla()
    {
        RuleFor(p => p.idModelo)
            .GreaterThan(0).WithMessage("El idModelo debe ser mayor que 0");

        RuleFor(p => p.talla)
            .GreaterThan(0).WithMessage("La talla debe ser mayor que 0")
            .LessThanOrEqualTo(50).WithMessage("La talla no puede ser mayor a 50");

        RuleFor(p => p.nombre)
            .NotEmpty().WithMessage("La zapatilla debe tener un nombre.")
            .MinimumLength(3).WithMessage("El nombre debe tener minimo 3 caracteres.")
            .MaximumLength(45).WithMessage("El nombre tiene un maximo de 45 caracteres.");

        RuleFor(p => p.stock)
            .GreaterThanOrEqualTo(0).WithMessage("El stock no puede ser negativo")
            .LessThanOrEqualTo(500).WithMessage("El stock no puede superar las 500 unidades");

        RuleFor(p => p.preciounitario)
            .GreaterThan(0).WithMessage("El precio unitario debe ser mayor que 0");
    }
}
