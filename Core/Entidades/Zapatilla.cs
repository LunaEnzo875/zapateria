namespace  Core.Entidades;

public class Zapatilla 
{
    public int idZapatilla {get; set;}
    public int idModelo {get; set;}
    public int talla {get; set;}
    public string nombre {get; set;}
    public int stock  {get; set;}
    
     public Zapatilla() { }

    public Zapatilla (int idZapatilla,int idModelo,int Talla,string Nombre,int Stock)
    {
        this.idZapatilla = idZapatilla;
        this.idModelo = idModelo;
        this.talla = Talla;
        this.nombre = Nombre;
        this.stock = Stock;
    }
}