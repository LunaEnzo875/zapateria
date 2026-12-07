using Core.Dto;
using Core.Entidades;
using Core.IService;
using calzadosExtension;

namespace Api.Endpoints;

public static class EndpointPais
{
	public static void MapEndpointsPais(this WebApplication app)
	{
		app.MapGet("/paises", (IPais service) =>
			service.GetPais().ToMinimalResult());

		app.MapGet("/paises/{idPais:int}", (int idPais, IPais service) =>
			service.DetallePais(idPais).ToMinimalResult());

		app.MapPost("/paises", (PaisRequest request, IPais service) =>
		{
			var pais = new Pais { Nombre = request.Nombre };
			return service.AltaPais(pais).ToMinimalResult();
		});
	}
}
