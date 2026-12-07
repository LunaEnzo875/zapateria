namespace Core.Entidades;

public class DetalleCompra
{
    public int numeroCompra {get; set;}
    public int idModelo {get; set;}
    public int talle {get; set;}
    public int idZapatilla {get; set;}
    public int precioUnitario {get; set;}
    public int cantidad {get; set;}


    public DetalleCompra() { }

    public DetalleCompra (int numeroCompra, int idModelo, int talle, int idZapatilla, int precioUnitario, int cantidad)
    {
        this.numeroCompra = numeroCompra;
        this.idModelo = idModelo;
        this.talle = talle;
        this.idZapatilla = idZapatilla;
        this.precioUnitario = precioUnitario;
        this.cantidad = cantidad;
    }
}