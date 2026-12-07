using Core.Dto;
using Core.Entidades;
using calzadosIService;
using calzadosExtension;

namespace Api.Endpoints;

public static class EndpointsCliente
{
    public static void MapEndpointsCliente(this WebApplication app)
    {
        app.MapGet("/clientes", (IClienteService service) =>
            service.GetClientes().ToMinimalResult());

        app.MapGet("/clientes/{idCliente:int}", (int idCliente, IClienteService service) =>
            service.DetalleCliente(idCliente).ToMinimalResult());

        app.MapPost("/clientes", (ClienteRequest request, IClienteService service) =>
        {
            var cliente = new Cliente
            {
                dni = request.dni,
                nombre = request.nombre,
                apellido = request.apellido,
                nacimiento = request.nacimiento,
                correo = request.correo
            };
            return service.AltaCliente(cliente).ToMinimalResult();
        });

        app.MapPut("/clientes/{idCliente:int}", (int idCliente, ClienteRequest request, IClienteService service) =>
        {
            var cliente = new Cliente
            {
                dni = request.dni,
                nombre = request.nombre,
                apellido = request.apellido,
                nacimiento = request.nacimiento,
                correo = request.correo
            };
            return service.UpdateCliente(cliente, idCliente).ToMinimalResult();
        });
    }
}
