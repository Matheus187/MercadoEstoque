using MercadoEstoque.Api.Models;
namespace MercadoEstoque.Api.Repositories;

public interface IProdutoRepository
{
    Task<Produto> AdicionarAsync(Produto produto);
    Task<List<Produto>> ObterTodosAsync();
    Task<Produto?> ObterPorIdAsync(int id);
    Task<Produto?> ObterPorCodigoBarrasAsync(string codigoBarras);
    Task<bool> DeletarProdutoPorIdAsync(int id);
    Task SalvarAlteracoesAsync();
}
