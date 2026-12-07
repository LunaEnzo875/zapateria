namespace Core.Dto;

public class ClienteRequest
{
    public int dni { get; set; }
    public string nombre { get; set; } = string.Empty;
    public string apellido { get; set; } = string.Empty;
    public DateTime nacimiento { get; set; }
    public string correo { get; set; } = string.Empty;
}
