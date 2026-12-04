using Core.Entidades;
using calzadosIService;

namespace Api.Endpoints;

public static class EndpointsCompra
{
    public static void MapEndpointsCompra(this WebApplication app)
    {
        app.MapGet("/compras", (IDetallleCompraService service) =>
        {
            var resultado = service.GetDetallleCompra();
            return resultado.Success
                ? Results.Ok(resultado.Data)
                : Results.NotFound(resultado);
        });

        app.MapPost("/compras", (Compra compra, ICompra service) =>
        {
            var resultado = service.AltaCompra(compra);
            return resultado.Success
                ? Results.Created("/compras", resultado.Data)
                : Results.BadRequest(resultado);
        });
    }
}
