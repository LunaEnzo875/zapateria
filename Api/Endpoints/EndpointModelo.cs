using Core.Dto;
using Core.Entidades;
using calzadosIService;
using calzadosExtension;

namespace Api.Endpoints;

public static class EndpointsModelo
{
    public static void MapEndpointsModelo(this WebApplication app)
    {
        app.MapGet("/modelos", (IModeloService service) =>
            service.GetModelo().ToMinimalResult());

        app.MapGet("/modelos/{idModelo:int}", (int idModelo, IModeloService service) =>
            service.DetalleModelo(idModelo).ToMinimalResult());

        app.MapGet("/modelos/ranking", (
            IModeloService service,
            int? fabricante_id = null,
            string? pais = null,
            int min_opiniones = 1,
            string orden = "desc",
            int limit = 20,
            int offset = 0) =>
            service.RankingModelo(fabricante_id, pais, min_opiniones, orden, limit, offset).ToMinimalResult());

        app.MapPost("/modelos", (ModeloRequest request, IModeloService service) =>
        {
            var modelo = new Modelo
            {
                idFabricante = request.idFabricante,
                nombre = request.nombre,
                idPaisOrigen = request.idPaisOrigen
            };
            return service.AltaModelo(modelo).ToMinimalResult();
        });
    }
}
