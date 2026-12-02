using FluentValidation;
using Core.Dto;
using Core.IRepositorio;
using System.Data;

namespace Service.Validacion;

    public class ValidadorZapatilla : AbstractValidator<ZapatillaDto>
    {
        private readonly IRepoZapatilla _repoZapatilla;
        public ValidadorZapatilla(IRepoZapatilla repoZapatilla)
        {
            _repoZapatilla = repoZapatilla;

           RuleFor(p => p.nombre)
           .MaximumLength(45).WithMessage("El nombre tiene un maximo de 45 caracteres.")
           .NotEmpty().WithMessage("La zapatilla debe tener un nombre.")
           .MinimumLength(3).WithMessage("El nombre debe tener minimo 3 caracteres.");

           RuleFor(p => p.stock)
           .NotEmpty().WithMessage("El stock no puede estar vacio");

           RuleFor(p => p.idModelo)
            .NotEmpty().WithMessage("El idModelo no puede estar vacio")
            .GreaterThan(0).WithMessage("El idModelo debe ser mayor que 0")
            .WithMessage("El idModelo ya existe en la base de datos");
        }
    }
