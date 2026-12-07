using Api;
using Api.Endpoints;
using Core.Entidades;
using Core.IRepositorio;
using Core.IService;
using Service;
using Scalar.AspNetCore;
using ServiceZapatos;
using Repositorio;
using calzadosIService;
using ZapatosRepo;
using FluentValidation;
using Core.Dto;
using Service.Validacion;
using Service.Servicios;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddScoped<IDataBaseConnectionService, DatabaseConnectionService>();
builder.Services.AddScoped<IGetRolActualService, CurrentRolService>();
builder.Services.AddScoped<IAdo, Ado>();

builder.Services.AddScoped<IValidator<ClienteDto>, ValidadorCliente>();
builder.Services.AddScoped<ValidadorCliente>();
builder.Services.AddScoped<ValidadorCompra>();
builder.Services.AddScoped<IValidator<DetalleCompraDto>, ValidadorDetCompra>();
builder.Services.AddScoped<ValidadorDetCompra>();
builder.Services.AddScoped<IValidator<DevolucionDto>, ValidadorDevolucion>();
builder.Services.AddScoped<ValidadorDevolucion>();
builder.Services.AddScoped<IValidator<Fabricante>, ValidadorFabricante>();
builder.Services.AddScoped<ValidadorFabricante>();
builder.Services.AddScoped<IValidator<Pais>, ValidacionPais>();
builder.Services.AddScoped<ValidacionPais>();
builder.Services.AddScoped<IValidator<Color>, ValidadorColor>();
builder.Services.AddScoped<ValidadorColor>();
builder.Services.AddScoped<IValidator<ModeloDto>, ValidadorModelo>();
builder.Services.AddScoped<ValidadorModelo>();
builder.Services.AddScoped<ValidadorOpinion>();
builder.Services.AddScoped<IValidator<ZapatillaDto>, ValidadorZapatilla>();
builder.Services.AddScoped<ValidadorZapatilla>();


builder.Services.AddScoped<IRepoCliente, Repocliente>();
builder.Services.AddScoped<IClienteService, ServiceCliente>();
builder.Services.AddScoped<IRepoColor, RepoColor>();
builder.Services.AddScoped<IColorService, ServiceColor>();
builder.Services.AddScoped<IRepoDetalleCompra, RepoDetalleCompra>();
builder.Services.AddScoped<IDetallleCompraService, ServiceDetCom>();
builder.Services.AddScoped<IRepoCompra, RepoCompra>();
builder.Services.AddScoped<ICompra, ServiceCompra>();
builder.Services.AddScoped<IRepoDevolucion, RepoDevolucion>();
builder.Services.AddScoped<IDevolucionService, ServiceDevolucion>();
builder.Services.AddScoped<IRepoFabricante, RepoFabricante>();
builder.Services.AddScoped<IFabricanteService, ServiceFabricante>();
builder.Services.AddScoped<IRepoModelo, RepoModelo>();
builder.Services.AddScoped<IModeloService, ServiModelo>();
builder.Services.AddScoped<IRepoOpinion, RepoOpinion>();
builder.Services.AddScoped<IOpinionService, ServiceOpinion>();
builder.Services.AddScoped<IRepoPais, RepoPais>();
builder.Services.AddScoped<IPais, ServicePais>();
builder.Services.AddScoped<IRepoZapatilla, RepoZapatilla>();
builder.Services.AddScoped<IZapatillaService, ServiceZapatilla>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference(); 
}

app.UseHttpsRedirection();

app.MapEndpointsCliente();
app.MapEndpointsColor();
app.MapEndpointsCompra();
app.MapEndpointsDetalleCompra();
app.MapEndpointsDevolucion();
app.MapEndpointsFabricante();
app.MapEndpointsModelo();
app.MapEndpointsOpinion();
app.MapEndpointsZapatilla();
app.MapEndpointsPais();

app.Run();