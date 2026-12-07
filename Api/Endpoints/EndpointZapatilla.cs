using Core.Dto;
using Core.Entidades;
using calzadosIService;
using calzadosExtension;

namespace Api.Endpoints;

public static class EndpointsZapatilla
{
    public static void MapEndpointsZapatilla(this WebApplication app)
    {
        app.MapGet("/zapatillas", (IZapatillaService service) =>
            service.GetZapatilla().ToMinimalResult());

        app.MapGet("/zapatillas/{idZapatilla:int}", (int idZapatilla, IZapatillaService service) =>
            service.DetalleZapatilla(idZapatilla).ToMinimalResult());

        app.MapPost("/zapatillas", (ZapatillaRequest request, IZapatillaService service) =>
        {
            var zapatilla = new Zapatilla
            {
                idModelo = request.idModelo,
                talla = request.talla,
                nombre = request.nombre,
                stock = request.stock,
                preciounitario = request.preciounitario
            };
            return service.AltaZapatilla(zapatilla).ToMinimalResult();
        });
    }
}
