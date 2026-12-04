using FluentValidation;
using Core.Dto;
using Core.IRepositorio;

namespace Service.Validacion;

    public class ValidadorCompra : AbstractValidator<CompraDto>
    {

    public ValidadorCompra()
    {
       

        RuleFor(x => x.idModelo)
            .NotEmpty().WithMessage("El id del modelo es obligatorio")
            .GreaterThan(0).WithMessage("El id del modelo debe ser mayor que 0");

        RuleFor(x => x.talle)
            .NotEmpty().WithMessage("El talle es obligatorio")
            .GreaterThan(0).WithMessage("El talle debe ser mayor que 0");

        RuleFor(x => x.idZapatilla)
            .NotEmpty().WithMessage("El id de la zapatilla es obligatorio")
            .GreaterThan(0).WithMessage("El id de la zapatilla debe ser mayor que 0");
                
        RuleFor(x => x.cantidad)
            .NotEmpty().WithMessage("La cantidad es obligatoria")
            .GreaterThan(0).WithMessage("La cantidad debe ser mayor que 0");
        }  
    }
  
