using Core.Dto;
using Core.Entidades;

namespace calzadosIService;

public interface IClienteService
{
    Result<IEnumerable<ClienteDto>> GetClientes();
    Result<ClienteDto>DetalleCliente(int idCliente);
    Result<ClienteDto> AltaCliente(Cliente cliente);
    Result<ClienteDto> UpdateCliente(Cliente cliente, int id);
}