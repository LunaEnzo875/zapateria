using FluentValidation;
using Core.Dto;
using Core.IRepositorio;

namespace Service.Validacion;
public class ValidadorCliente : AbstractValidator<ClienteDto>
{
    private readonly IRepoCliente _repositorioCliente;
    public ValidadorCliente(IRepoCliente repositorioCliente)
    {
        _repositorioCliente = repositorioCliente;

        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio")
            .MinimumLength(3).WithMessage("El nombre de color debe tener minimo 3 caracteres")
            .MaximumLength(50).WithMessage("El nombre no puede tener más de 50 caracteres");

        RuleFor(x => x.apellido)
            .NotEmpty().WithMessage("El apellido es obligatorio")
            .MinimumLength(3).WithMessage("El nombre de color debe tener minimo 3 caracteres")
            .MaximumLength(20).WithMessage("El apellido no puede tener más de 20 caracteres");
        RuleFor(x => x.Dni)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0).WithMessage("El Dni debe ser mayor que 0")
            .Must(dni => _repositorioCliente.DetalleClienteXIdUsuario(dni) is null)
            .WithMessage("El Dni ya existe en la base de datos");
    }
}

