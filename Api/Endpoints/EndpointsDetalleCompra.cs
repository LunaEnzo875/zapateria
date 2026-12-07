using calzadosIService;
using calzadosExtension;

namespace Api.Endpoints;

public static class EndpointsDetalleCompra
{
    public static void MapEndpointsDetalleCompra(this WebApplication app)
    {
        app.MapGet("/detalleCompra", (IDetallleCompraService service) =>
            service.GetDetallleCompra().ToMinimalResult());

        app.MapGet("/detalleCompra/{numeroCompra:int}", (int numeroCompra, IDetallleCompraService service) =>
            service.DetCompra(numeroCompra).ToMinimalResult());
    }
}
