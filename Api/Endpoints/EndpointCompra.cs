using Core.Entidades;
using calzadosIService;
using calzadosExtension;
namespace Api.Endpoints;

public static class EndpointsCompra
{
    public static void MapEndpointsCompra(this WebApplication app)
    {
    app.MapPost("/compras", (Compra compra, ICompra service) =>
        service.AltaCompra(compra).ToMinimalResult());
    }
}
   
