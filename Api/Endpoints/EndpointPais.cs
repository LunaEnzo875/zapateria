using Core.Entidades;
using Core.IService;

namespace Api.Endpoints;

public static class EndpointPais
{
	public static void MapEndpointsPais(this WebApplication app)
	{
		app.MapGet("/paises", (IPais service) =>
		{
			var resultado = service.GetPais();
			return resultado.Success
				? Results.Ok(resultado.Data)
				: Results.NotFound(resultado);
		});

		app.MapGet("/paises/{idPais:int}", (int idPais, IPais service) =>
		{
			var resultado = service.DetallePais(idPais);
			return resultado.Success
				? Results.Ok(resultado.Data)
				: Results.NotFound(resultado);
		});

		app.MapPost("/paises", (Pais pais, IPais service) =>
		{
			var resultado = service.AltaPais(pais);
			return resultado.Success
				? Results.Created($"/paises/{resultado.Data!.idPais}", resultado.Data)
				: Results.BadRequest(resultado);
		});
	}
}
