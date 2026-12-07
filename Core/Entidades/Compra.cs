namespace Core.Entidades;

public class Compra
{
    public int numeroCompra { get; set; }
    public int dni { get; set; }
    public DateTime fechaHora { get; set; }

    public Compra() { }

    public Compra(int dni, DateTime fechaHora)
    {
        this.dni = dni;
        this.fechaHora = fechaHora;
    }
}
