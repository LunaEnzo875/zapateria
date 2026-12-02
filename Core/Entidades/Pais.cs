namespace Core.Entidades;

public class Pais 
{
    public int idPais {get; set;}
    public string Nombre {get; set;}
    public Pais (int idPais,string nombre)
    {
        this.idPais = idPais;
        this.Nombre = nombre;
    }
}