
using API.DTOs;

namespace API.Services;
public interface IProdutoService
{
    Task<List<ProdutoDto>> GetProdutosAsync();
    Task PutProdutosAsync(ProdutoDto dto);
}