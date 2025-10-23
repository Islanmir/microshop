namespace Stock.Models;

public class Product
{
    public int Id { get; set; }
    public string Nome { get; set; } = default!;
    public string Descricao { get; set; } = default!;
    public decimal Preco { get; set; }
    public int Quantidade { get; set; }
}
