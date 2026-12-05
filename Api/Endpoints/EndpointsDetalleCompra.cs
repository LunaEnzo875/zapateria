using Core.Entidades;
using calzadosIService;

namespace Api.Endpoints;

public static class EndpointsDetalleCompra
{
    public static void MapEndpointsDetalleCompra(this WebApplication app)
    {
        app.MapGet("/detalleCompra", (IDetallleCompraService service) =>
        {
            var resultado = service.GetDetallleCompra();
            return resultado.Success
                ? Results.Ok(resultado.Data)
                : Results.NotFound(resultado);
        });

        app.MapGet("/detalleCompra/{numeroCompra:int}", (int numeroCompra, IDetallleCompraService service) =>
        {
            var resultado = service.DetCompra(numeroCompra);
            return resultado.Success
                ? Results.Ok(resultado.Data)
                : Results.NotFound(resultado.Message);
        });
    }
}
