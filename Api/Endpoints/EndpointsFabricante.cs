using Core.Dto;
using Core.Entidades;
using calzadosIService;
using calzadosExtension;

namespace Api.Endpoints;

public static class EndpointsFabricante
{
    public static void MapEndpointsFabricante(this WebApplication app)
    {
        app.MapGet("/fabricantes", (IFabricanteService service) =>
            service.GetFabricante().ToMinimalResult());

        app.MapGet("/fabricantes/{idFabricante:int}", (int idFabricante, IFabricanteService service) =>
            service.DetalleFabricante(idFabricante).ToMinimalResult());

        app.MapPost("/fabricantes", (FabricanteRequest request, IFabricanteService service) =>
        {
            var fabricante = new Fabricante { NombreFab = request.NombreFab };
            return service.AltaFabricante(fabricante).ToMinimalResult();
        });
    }
}
