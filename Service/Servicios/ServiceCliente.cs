using Core.IRepositorio;
using Core.Dto;
using Core.Entidades;
using calzadosIService;
using Service.Validacion;

namespace ServiceZapatos;

public class ServiceCliente : IClienteService
{
    readonly IRepoCliente _ICliente;
    readonly ValidadorCliente _validadorCliente;

    public ServiceCliente(IRepoCliente ICliente, ValidadorCliente validadorCliente)
    {
        _ICliente = ICliente;
        _validadorCliente = validadorCliente;
    }

    private static ClienteDto ToDto(Cliente C) => new ClienteDto
    {
        idCliente = C.idCliente,
        Dni = C.dni,
        Nombre = C.nombre,
        apellido = C.apellido,
        Correo = C.correo,
        nacimiento = C.nacimiento
    };

    public Result<IEnumerable<ClienteDto>> GetClientes() =>
        Result<IEnumerable<ClienteDto>>.Ok(_ICliente.GetClientes().Select(ToDto));

    public Result<ClienteDto> DetalleCliente(int idCliente)
    {
        var cliente = _ICliente.DetalleCliente(idCliente);
        if (cliente is null)
            return Result<ClienteDto>.NotFound($"No se encontró el cliente con id {idCliente}");
        return Result<ClienteDto>.Ok(ToDto(cliente));
    }

    public Result<ClienteDto> AltaCliente(Cliente cliente)
    {
        var dto = ToDto(cliente);
        var validacion = _validadorCliente.Validate(dto);
        if (!validacion.IsValid)
        {
            var errores = string.Join(", ", validacion.Errors.Select(e => e.ErrorMessage));
            return Result<ClienteDto>.BadRequest($"Error de validación: {errores}");
        }

        if (_ICliente.ExisteDni(cliente.dni))
            return Result<ClienteDto>.Conflict("El Dni ya existe en la base de datos");

        cliente.idCliente = _ICliente.AltaCliente(cliente);
        return Result<ClienteDto>.Created(ToDto(cliente));
    }

    public Result<ClienteDto> UpdateCliente(Cliente cliente, int id)
    {
        var existente = _ICliente.DetalleCliente(id);
        if (existente is null)
            return Result<ClienteDto>.NotFound($"No se encontró el cliente con id {id}");

        var dto = ToDto(cliente);
        var validacion = _validadorCliente.Validate(dto);
        if (!validacion.IsValid)
        {
            var errores = string.Join(", ", validacion.Errors.Select(e => e.ErrorMessage));
            return Result<ClienteDto>.BadRequest($"Error de validación: {errores}");
        }

        if (cliente.dni != existente.dni && _ICliente.ExisteDni(cliente.dni))
            return Result<ClienteDto>.Conflict("El Dni ya existe en la base de datos");

        _ICliente.UpdateCliente(cliente, id);
        cliente.idCliente = id;
        return Result<ClienteDto>.Ok(ToDto(cliente));
    }
}
