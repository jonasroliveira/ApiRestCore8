using API.DTOs;

namespace API.Repositories;

public interface IProdutoRepository
{
    Task<List<ProdutoDto>> GetAsync();
    Task UpdateAsync(ProdutoDto dto);
}