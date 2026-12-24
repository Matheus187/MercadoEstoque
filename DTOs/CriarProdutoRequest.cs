namespace MercadoEstoque.Api.DTOs;

public class CriarProdutoRequest
{
    public string Nome { get; set; } = string.Empty;
    public string CodigoBarras { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int QuantidadeEstoque { get; set; }
}
