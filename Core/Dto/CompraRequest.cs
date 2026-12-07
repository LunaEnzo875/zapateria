namespace Core.Dto;

public class CompraRequest
{
    public int dni { get; set; }
    public List<ItemCompraRequest> items { get; set; } = new();
}

public class ItemCompraRequest
{
    public int idZapatilla { get; set; }
    public int cantidad { get; set; }
}
