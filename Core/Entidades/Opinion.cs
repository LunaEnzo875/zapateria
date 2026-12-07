namespace Core.Entidades;

public class Opinion
{
    public int idModelo { get; set; }
    public int dni { get; set; }
    public DateTime fechaHora { get; set; }
    public string descripcion { get; set; } = string.Empty;
    public decimal puntaje { get; set; }

    public Opinion(int dni, int idModelo, DateTime fechaHora, string descripcion, decimal puntaje)
    {
        this.dni = dni;
        this.idModelo = idModelo;
        this.fechaHora = fechaHora;
        this.descripcion = descripcion;
        this.puntaje = puntaje;
    }
}
