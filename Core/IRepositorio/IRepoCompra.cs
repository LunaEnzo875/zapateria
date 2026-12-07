using Core.Entidades;

namespace Core.IRepositorio;

public interface IRepoCompra
{
    int AltaCompra(Compra compra, IEnumerable<DetalleCompra> items);
}
