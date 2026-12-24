using Microsoft.AspNetCore.Mvc;
using MercadoEstoque.Api.DTOs;
using MercadoEstoque.Api.Services;

namespace MercadoEstoque.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoService _service;

    public ProdutosController(IProdutoService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<ActionResult<ProdutoResponse>> Criar([FromBody] CriarProdutoRequest request)
    {
        var resposta = await _service.CriarAsync(request);
        return CreatedAtAction(nameof(ObterPorId), new { id = resposta.Id }, resposta);
    }

    [HttpGet]
    public async Task<ActionResult<List<ProdutoResponse>>> ObterTodos()
    {
        var lista = await _service.ObterTodosAsync();
        return Ok(lista);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProdutoResponse>> ObterPorId(int id)
    {
        var produto = await _service.ObterPorIdAsync(id);

        if (produto == null)
        {
            return NotFound(new { erro = "Produto não encontrado" });
        }

        return Ok(produto);
    }

    [HttpPatch("{id:int}")]
    public async Task<ActionResult<ProdutoResponse>> Modificar(int id, [FromBody] AtualizarProdutoRequest produto)
    {
        var produtoAtualizado = await _service.AtualizarProduto(produto, id);

        if (produtoAtualizado is null)
            return NotFound(new { erro = "Produto não encontrado" });

        return Ok(produtoAtualizado);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Deletar(int id){
        var resposta = await _service.DeletarProduto(id);

        if (!resposta) { return NotFound(new { erro = "Produto não encontrado" }); }

        return NoContent();
    }
}
