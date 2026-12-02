using Core.Entidades;
using Core.Dto;
using calzadosIService;

namespace Api.Endpoints;

public static class EndpointsZapatilla
{
	public static void MapEndpointsZapatilla(this WebApplication app)
	{
		app.MapGet("/zapatillas", (IZapatillaService service) =>
		{
			var resultado = service.GetZapatilla();
			return resultado.Success
				? Results.Ok(resultado.Data)
				: Results.NotFound(resultado);
		});

		app.MapGet("/zapatillas/{idZapatilla:int}", (int idZapatilla, IZapatillaService service) =>
		{
			var resultado = service.DetalleZapatilla(idZapatilla);
			return resultado.Success
				? Results.Ok(resultado.Data)
				: Results.NotFound(resultado);
		});

		app.MapPost("/zapatillas", (Zapatilla zapatilla, IZapatillaService service) =>
		{
			var resultado = service.AltaZapatilla(zapatilla);
			return resultado.Success
				? Results.Created($"/zapatillas/{zapatilla.idZapatilla}", resultado.Data)
				: Results.BadRequest(resultado);
		});
	}
}
