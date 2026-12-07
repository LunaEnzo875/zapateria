using System.Globalization;
using System.Text.Json.Serialization;
using Core.Entidades;
using calzadosIService;
using calzadosExtension;

namespace Api.Endpoints;

public static class EndpointOpinion
{
    public static void MapEndpointsOpinion(this WebApplication app)
    {
        app.MapPost("/modelos/{id:int}/opiniones", (int id, CrearOpinionRequest request, IOpinionService service) =>
        {
            if (!int.TryParse(request.ClienteDni, NumberStyles.None, CultureInfo.InvariantCulture, out var dni))
                return Results.BadRequest(new { message = "cliente_dni debe ser un DNI numérico" });

            var opinion = new Opinion(dni, id, DateTime.Now, request.Descripcion ?? string.Empty, request.Nota);
            return service.AltaOpinion(opinion).ToMinimalResult();
        });
    }
}

public sealed class CrearOpinionRequest
{
    [JsonRequired]
    [JsonPropertyName("cliente_dni")]
    public string? ClienteDni { get; set; }

    [JsonRequired]
    [JsonPropertyName("descripcion")]
    public string? Descripcion { get; set; }

    [JsonRequired]
    [JsonPropertyName("nota")]
    public decimal Nota { get; set; }
}
