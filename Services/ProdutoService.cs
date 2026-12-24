using MercadoEstoque.Api.DTOs;
using MercadoEstoque.Api.Models;
using MercadoEstoque.Api.Repositories;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace MercadoEstoque.Api.Services;

public class ProdutoService : IProdutoService
{
    private readonly IProdutoRepository _repository;

    public ProdutoService(IProdutoRepository repository)
    {
        _repository = repository;
    }

    private static void ValidarCampos(string? nome, string? codigoBarras, decimal? preco, int? quantidadeEstoque)
    {
        if (nome is not null && string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome não pode ser vazio.");

        if (codigoBarras is not null && string.IsNullOrWhiteSpace(codigoBarras))
            throw new ArgumentException("Código de barras não pode ser vazio.");

        if (preco <= 0)
            throw new ArgumentException("Preço deve ser maior que zero.");

        if (quantidadeEstoque < 0)
            throw new ArgumentException("Quantidade em estoque não pode ser negativa.");
    }

    private static ProdutoResponse MapearParaResposta(Produto p) => new()
    {
        Id = p.Id,
        Nome = p.Nome,
        CodigoBarras = p.CodigoBarras,
        Preco = p.Preco,
        QuantidadeEstoque = p.QuantidadeEstoque
    };

    public async Task<ProdutoResponse> CriarAsync(CriarProdutoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Nome))
            throw new ArgumentException("É necessário preencher o nome.");

        if (string.IsNullOrWhiteSpace(request.CodigoBarras))
            throw new ArgumentException("É necessário preencher o código de barras.");

        if (request.Preco <= 0)
            throw new ArgumentException("É necessário o preço ser maior que zero.");

        if (request.QuantidadeEstoque < 0)
            throw new ArgumentException("A quantidade em estoque não pode ser menor que 0.");

        var nomeLimpo = request.Nome.Trim();
        var codigoLimpo = request.CodigoBarras.Trim();

        var produtoExistente = await _repository.ObterPorCodigoBarrasAsync(codigoLimpo);
        if (produtoExistente is not null)
            throw new InvalidOperationException("Este código de barras já existe.");

        var novoProduto = new Produto
        {
            Nome = nomeLimpo,
            Preco = request.Preco,
            CodigoBarras = codigoLimpo,
            QuantidadeEstoque = request.QuantidadeEstoque
        };

        Produto produtoSalvo;

        try
        {
            produtoSalvo = await _repository.AdicionarAsync(novoProduto);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException { SqlState: "23505" })
        {
            throw new InvalidOperationException("Este código de barras já existe.", ex);
        }

        return MapearParaResposta(produtoSalvo);
    }

    public async Task<List<ProdutoResponse>> ObterTodosAsync()
    {
        var listaProdutos = await _repository.ObterTodosAsync();
        return listaProdutos.Select(MapearParaResposta).ToList();
    }

    public async Task<ProdutoResponse?> ObterPorIdAsync(int id)
    {
        var busca = await _repository.ObterPorIdAsync(id);
        return busca is null ? null : MapearParaResposta(busca);
    }

    public async Task<ProdutoResponse?> ObterPorCodigoAsync(string codigo)
    {
        var codigoLimpo = codigo.Trim();
        var produto = await _repository.ObterPorCodigoBarrasAsync(codigoLimpo);
        return produto is null ? null : MapearParaResposta(produto);
    }

    public async Task<ProdutoResponse?> AtualizarProduto(AtualizarProdutoRequest produto, int id)
    {
        ValidarCampos(produto.Nome, produto.CodigoBarras, produto.Preco, produto.QuantidadeEstoque);

        var produtoVelho = await _repository.ObterPorIdAsync(id);
        if (produtoVelho is null)
            return null;

        if (produto.Nome is not null)
            produtoVelho.Nome = produto.Nome.Trim();
        if (produto.QuantidadeEstoque is int quantidade)
            produtoVelho.QuantidadeEstoque = quantidade;
        if (produto.CodigoBarras is not null)
            produtoVelho.CodigoBarras = produto.CodigoBarras.Trim();
        if (produto.Preco is decimal preco)
            produtoVelho.Preco = preco;

        try
        {
            await _repository.SalvarAlteracoesAsync();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException { SqlState: "23505" })
        {
            throw new InvalidOperationException("Este código de barras já existe.", ex);
        }

        return MapearParaResposta(produtoVelho);
    }

    public async Task<bool> DeletarProduto(int id)
    {
        return await _repository.DeletarProdutoPorIdAsync(id);
    }
}
