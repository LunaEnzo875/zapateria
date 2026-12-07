using FluentValidation;
using Core.Dto;

namespace Service.Validacion;

public class ValidadorCompra : AbstractValidator<CompraRequest>
{
    public ValidadorCompra()
    {
        RuleFor(x => x.dni)
            .GreaterThan(0).WithMessage("El dni debe ser mayor que 0");

        RuleFor(x => x.items)
            .NotEmpty().WithMessage("La compra debe tener al menos un ítem");

        RuleForEach(x => x.items).ChildRules(item =>
        {
            item.RuleFor(i => i.idZapatilla)
                .GreaterThan(0).WithMessage("El idZapatilla debe ser mayor que 0");

            item.RuleFor(i => i.cantidad)
                .GreaterThan(0).WithMessage("La cantidad debe ser mayor que 0");
        });
    }
}
