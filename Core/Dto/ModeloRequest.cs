namespace Core.Dto;

public class ModeloRequest
{
    public int idFabricante { get; set; }
    public string nombre { get; set; } = string.Empty;
    public int idPaisOrigen { get; set; }
}
