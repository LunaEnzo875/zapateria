using Core.IRepositorio;
using Core.Dto;
using Core.IService;
using Core.Entidades;
using calzadosIService;

namespace ServiceZapatos;

public class ServiceCliente : IClienteService
{
    readonly IRepoCliente _ICliente;
    public ServiceCliente(IRepoCliente ICliente)
    {
        _ICliente = ICliente;
    }

    private static ClienteDto ToDto(Cliente C) => new ClienteDto
    {
        idCliente = C.idCliente,
        Dni = C.dni,
        Nombre = C.nombre,
        apellido = C.apellido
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
        _ICliente.AltaCliente(cliente);
        return Result<ClienteDto>.Created(new ClienteDto
        {
            idCliente = cliente.idCliente,
            Dni = cliente.dni,
            Nombre = cliente.nombre,
            apellido = cliente.apellido
        });
    }

   
}