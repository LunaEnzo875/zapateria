namespace Core.Dto;

public class RankingModeloDto
{
    public int modelo_id { get; set; }
    public string nombre { get; set; } = string.Empty;
    public string fabricante { get; set; } = string.Empty;
    public string pais_origen { get; set; } = string.Empty;
    public decimal promedio { get; set; }
    public int cantidad_opiniones { get; set; }
    public int stock_total { get; set; }
}

public class RankingResponse
{
    public int total { get; set; }
    public List<RankingModeloDto> items { get; set; } = new();
}
