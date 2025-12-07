namespace API.DTOs;

public class ProdutoDto
{
    public int Id { get; set; }
    public string Produto { get; set; }
    public string Descricao { get; set; }
    public decimal Valor { get; set; }
    public string Obs { get; set; }
}