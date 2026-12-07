using Core.Entidades;
using Core.Dto;
using Core.IRepositorio;
using calzadosIService;
using Service.Validacion;

namespace ServiceZapatos;

public class ServiModelo : IModeloService
{
    private readonly IRepoModelo _repoModelo;
    private readonly IRepoFabricante _repoFabricante;
    private readonly IRepoPais _repoPais;
    private readonly ValidadorModelo _validadorModelo;

    public ServiModelo(
        IRepoModelo repoModelo,
        IRepoFabricante repoFabricante,
        IRepoPais repoPais,
        ValidadorModelo validadorModelo)
    {
        _repoModelo = repoModelo;
        _repoFabricante = repoFabricante;
        _repoPais = repoPais;
        _validadorModelo = validadorModelo;
    }

    public Result<IEnumerable<ModeloDto>> GetModelo() =>
        Result<IEnumerable<ModeloDto>>.Ok(_repoModelo.GetModelo());

    public Result<ModeloDto> DetalleModelo(int idModelo)
    {
        var modelo = _repoModelo.DetalleModelo(idModelo);
        return modelo is null
            ? Result<ModeloDto>.NotFound($"No se encontró el modelo con id {idModelo}")
            : Result<ModeloDto>.Ok(modelo);
    }

    public Result<ModeloDto> AltaModelo(Modelo modelo)
    {
        var nuevoModelo = new ModeloDto
        {
            idFabricante = modelo.idFabricante,
            Nombre = modelo.nombre,
            idPaisOrigen = modelo.idPaisOrigen
        };

        var validacion = _validadorModelo.Validate(nuevoModelo);
        if (!validacion.IsValid)
        {
            var errores = string.Join(", ", validacion.Errors.Select(e => e.ErrorMessage));
            return Result<ModeloDto>.BadRequest($"Error de validación: {errores}");
        }

        if (_repoFabricante.DetalleFabricante(modelo.idFabricante) is null)
            return Result<ModeloDto>.NotFound($"No se encontró el fabricante con id {modelo.idFabricante}");

        if (_repoPais.DetallePais(modelo.idPaisOrigen) is null)
            return Result<ModeloDto>.NotFound($"No se encontró el país con id {modelo.idPaisOrigen}");

        _repoModelo.AltaModelo(nuevoModelo);
        return Result<ModeloDto>.Created(nuevoModelo);
    }

    public Result<RankingResponse> RankingModelo(int? fabricanteId, string? pais, int minOpiniones, string orden, int limit, int offset)
    {
        if (minOpiniones < 1)
            return Result<RankingResponse>.BadRequest("min_opiniones debe ser al menos 1");

        string direccion = orden.ToLowerInvariant() switch
        {
            "asc" => "ASC",
            "desc" => "DESC",
            _ => ""
        };

        if (direccion.Length == 0)
            return Result<RankingResponse>.BadRequest("orden debe ser 'asc' o 'desc'");

        if (limit < 1)
            return Result<RankingResponse>.BadRequest("limit debe ser mayor que 0");

        if (offset < 0)
            return Result<RankingResponse>.BadRequest("offset no puede ser negativo");

        int total = _repoModelo.ContarRanking(fabricanteId, pais, minOpiniones);
        var items = _repoModelo.RankingModelo(fabricanteId, pais, minOpiniones, direccion, limit, offset).ToList();

        return Result<RankingResponse>.Ok(new RankingResponse
        {
            total = total,
            items = items
        });
    }
}
