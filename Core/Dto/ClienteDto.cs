namespace Core.Dto;

public class ClienteDto
{
    public int idCliente { get; set; }
    public int Dni { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string apellido { get; set; } = string.Empty;
    public DateTime nacimiento { get; set; }
    public string Correo { get; set; } = string.Empty;
}
