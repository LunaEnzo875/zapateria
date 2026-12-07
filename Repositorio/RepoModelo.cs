using Core.Dto;
using Core.IService;
using Core.IRepositorio;
using Dapper;

namespace ZapatosRepo;

public class RepoModelo : Repo, IRepoModelo
{
    public RepoModelo(IAdo ado) : base(ado) { }

    private static readonly string _altaModelo = @"
        INSERT INTO Modelo (idFabricante, nombre, idPais)
        VALUES (@idFabricante, @Nombre, @idPaisOrigen);
        SELECT LAST_INSERT_ID();";

    public void AltaModelo(ModeloDto modelo)
    {
        modelo.idModelo = _conexion.ExecuteScalar<int>(_altaModelo, new
        {
            modelo.idFabricante,
            modelo.Nombre,
            modelo.idPaisOrigen
        });
    }

    private static readonly string _modelo = @"
        SELECT idModelo, idFabricante, nombre AS Nombre, idPais AS idPaisOrigen
        FROM Modelo";

    public IEnumerable<ModeloDto> GetModelo()
    {
        return _conexion.Query<ModeloDto>(_modelo);
    }

    private static readonly string _detalleModelo = @"
        SELECT idModelo, idFabricante, nombre AS Nombre, idPais AS idPaisOrigen
        FROM Modelo
        WHERE idModelo = @idModelo";

    public ModeloDto? DetalleModelo(int idModelo)
    {
        return _conexion.QueryFirstOrDefault<ModeloDto>(_detalleModelo, new { idModelo });
    }

    public int ContarRanking(int? fabricanteId, string? pais, int minOpiniones)
    {
        const string sql = @"
            SELECT COUNT(*)
            FROM (
                SELECT m.idModelo
                FROM Opinion o
                INNER JOIN Modelo m ON m.idModelo = o.idModelo
                INNER JOIN Pais p ON p.idPais = m.idPais
                WHERE (@fabricanteId IS NULL OR m.idFabricante = @fabricanteId)
                  AND (@pais IS NULL OR p.nombre = @pais)
                GROUP BY m.idModelo
                HAVING COUNT(*) >= @minOpiniones
            ) t";

        return _conexion.ExecuteScalar<int>(sql, new { fabricanteId, pais, minOpiniones });
    }

    public IEnumerable<RankingModeloDto> RankingModelo(int? fabricanteId, string? pais, int minOpiniones, string orden, int limit, int offset)
    {
        string sql = $@"
            SELECT
                m.idModelo AS modelo_id,
                m.nombre AS nombre,
                f.NombreFab AS fabricante,
                p.nombre AS pais_origen,
                ROUND(AVG(o.puntaje), 2) AS promedio,
                COUNT(*) AS cantidad_opiniones,
                CAST(COALESCE(s.stock_total, 0) AS SIGNED) AS stock_total
            FROM Opinion o
            INNER JOIN Modelo m ON m.idModelo = o.idModelo
            INNER JOIN Fabricante f ON f.idFabricante = m.idFabricante
            INNER JOIN Pais p ON p.idPais = m.idPais
            LEFT JOIN (
                SELECT idModelo, SUM(stock) AS stock_total
                FROM Zapatilla
                GROUP BY idModelo
            ) s ON s.idModelo = m.idModelo
            WHERE (@fabricanteId IS NULL OR m.idFabricante = @fabricanteId)
              AND (@pais IS NULL OR p.nombre = @pais)
            GROUP BY m.idModelo, m.nombre, f.NombreFab, p.nombre, s.stock_total
            HAVING COUNT(*) >= @minOpiniones
            ORDER BY promedio {orden}, m.idModelo ASC
            LIMIT @limit OFFSET @offset";

        return _conexion.Query<RankingModeloDto>(sql, new { fabricanteId, pais, minOpiniones, limit, offset });
    }
}
