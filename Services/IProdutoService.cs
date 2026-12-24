using MercadoEstoque.Api.DTOs;

namespace MercadoEstoque.Api.Services;

public interface IProdutoService
{
    Task<ProdutoResponse> CriarAsync(CriarProdutoRequest request);
    Task<List<ProdutoResponse>> ObterTodosAsync();
    Task<ProdutoResponse?> ObterPorIdAsync(int id);
    Task<ProdutoResponse?> ObterPorCodigoAsync(string codigoBarras);
    Task<ProdutoResponse?> AtualizarProduto(AtualizarProdutoRequest produto, int id);
    Task<bool> DeletarProduto(int id);
}
