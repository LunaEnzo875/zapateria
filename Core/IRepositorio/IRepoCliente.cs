using Core.Dto;
using Core.Entidades;
namespace Core.IRepositorio;

public interface IRepoCliente
{
    IEnumerable<Cliente> GetClientes();
    Cliente? DetalleCliente(int idCliente);
    int AltaCliente(Cliente cliente);
    void UpdateCliente(Cliente cliente, int id);
    Cliente? DetalleClienteXIdUsuario(int idUsuario);
}
