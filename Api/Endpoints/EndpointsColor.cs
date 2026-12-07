using Core.Dto;
using Core.Entidades;
using calzadosIService;
using calzadosExtension;

namespace Api.Endpoints;

public static class EndpointsColor
{
    public static void MapEndpointsColor(this WebApplication app)
    {
        app.MapGet("/colores", (IColorService service) =>
            service.GetColor().ToMinimalResult());

        app.MapGet("/colores/{idColor:int}", (int idColor, IColorService service) =>
            service.DetalleColor(idColor).ToMinimalResult());

        app.MapPost("/colores", (ColorRequest request, IColorService service) =>
        {
            var color = new Color { nombre = request.nombre };
            return service.AltaColor(color).ToMinimalResult();
        });
    }
}
