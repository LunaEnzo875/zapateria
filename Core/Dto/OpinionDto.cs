namespace Core.Dto;

public class OpinionDto
{
    public int idModelo { get; set; }
    public int dni { get; set; }
    public DateTime fechaHora { get; set; }
    public string descripcion { get; set; } = string.Empty;
    public decimal puntaje { get; set; }
}
