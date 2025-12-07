using API.DTOs;
using API.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/produto")]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoService _service;

    public ProdutosController(IProdutoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await _service.GetProdutosAsync());
    }

    [HttpPut]
    public async Task<IActionResult> Put([FromBody] ProdutoDto dto)
    {
        await _service.PutProdutosAsync(dto);
        return NoContent();
    }
}