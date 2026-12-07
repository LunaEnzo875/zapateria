using FluentValidation;
using Core.Dto;

namespace Service.Validacion;

public class ValidadorCliente : AbstractValidator<ClienteDto>
{
    public ValidadorCliente()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio")
            .MinimumLength(3).WithMessage("El nombre debe tener minimo 3 caracteres")
            .MaximumLength(45).WithMessage("El nombre no puede tener más de 45 caracteres");

        RuleFor(x => x.apellido)
            .NotEmpty().WithMessage("El apellido es obligatorio")
            .MinimumLength(3).WithMessage("El apellido debe tener minimo 3 caracteres")
            .MaximumLength(45).WithMessage("El apellido no puede tener más de 45 caracteres");

        RuleFor(x => x.Dni)
            .GreaterThan(0).WithMessage("El Dni debe ser mayor que 0");

        RuleFor(x => x.Correo)
            .NotEmpty().WithMessage("El correo es obligatorio")
            .MaximumLength(45).WithMessage("El correo no puede tener más de 45 caracteres")
            .EmailAddress().WithMessage("El correo no es válido");

        RuleFor(x => x.nacimiento)
            .NotEmpty().WithMessage("La fecha de nacimiento es obligatoria")
            .LessThan(DateTime.Now).WithMessage("La fecha de nacimiento debe ser menor a la fecha actual");
    }
}
