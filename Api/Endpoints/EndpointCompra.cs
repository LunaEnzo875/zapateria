using Core.Dto;
using calzadosIService;
using calzadosExtension;

namespace Api.Endpoints;

public static class EndpointsCompra
{
    public static void MapEndpointsCompra(this WebApplication app)
    {
        app.MapPost("/compras", (CompraRequest request, ICompra service) =>
            service.AltaCompra(request).ToMinimalResult());
    }
}
