namespace Core.Dto;

public class ZapatillaRequest
{
    public int idModelo { get; set; }
    public int talla { get; set; }
    public string nombre { get; set; } = string.Empty;
    public int stock { get; set; }
    public int preciounitario { get; set; }
}
