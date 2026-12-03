using Core.IRepositorio;
using Core.Dto;
using Core.IService;
using Core.Entidades;
using calzadosIService;
using Service.Validacion;

namespace ServiceZapatos;

public class ServiceCliente : IClienteService
{
    readonly IRepoCliente _ICliente;
    readonly ValidadorCliente _validadorCliente;
    public ServiceCliente(IRepoCliente ICliente,ValidadorCliente IValidadorCliente)
    {
        _ICliente = ICliente;
        _validadorCliente = IValidadorCliente;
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

    Result<IEnumerable<ClienteDto>> IClienteService.GetClientes() => Result<IEnumerable<ClienteDto>>.Ok(_ICliente.GetClientes().Select(ToDto));
    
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

        _ICliente.AltaCliente(cliente);
        return Result<ClienteDto>.Created(new ClienteDto
        {
            idCliente = cliente.idCliente,
            Dni = cliente.dni,
            Nombre = cliente.nombre,
            apellido = cliente.apellido,
            Correo = cliente.correo
        });
    }

   public Result<ClienteDto> UpdateCliente(Cliente cliente, int id)
    {
        var dto = ToDto(cliente);
        var validacion = _validadorCliente.Validate(dto);
        if (!validacion.IsValid)
        {
            var errores = string.Join(", ", validacion.Errors.Select(e => e.ErrorMessage));
            return Result<ClienteDto>.BadRequest($"Error de validación: {errores}");
        }

        _ICliente.UpdateCliente(cliente, id);
        return Result<ClienteDto>.Ok(new ClienteDto
        {
            idCliente = cliente.idCliente,
            Dni = cliente.dni,
            Nombre = cliente.nombre,
            apellido = cliente.apellido,
            Correo = cliente.correo
        });
    }
    
}