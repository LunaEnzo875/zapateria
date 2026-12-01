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

    Result<IEnumerable<ClienteDto>> IClienteService.GetClientes() => Result<IEnumerable<ClienteDto>>.Ok(_ICliente.GetClientes());
    
    public Result<ClienteDto> DetalleCliente(int idCliente)
    {
        var cliente = _ICliente.DetalleCliente(idCliente);
        if (cliente is null)
        return Result<ClienteDto>.NotFound($"No se encontró el cliente con id {idCliente}");

        return Result<ClienteDto>.Ok(new ClienteDto
    {
        idCliente = cliente.idCliente,
        Dni = cliente.dni,
        Nombre = cliente.nombre,
        apellido = cliente.apellido
    });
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