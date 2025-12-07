using API.DTOs;
using API.Repositories;

namespace API.Services;

public class ProdutoService : IProdutoService
{

    private readonly IProdutoRepository _produtoRepository;

    public ProdutoService(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task<List<ProdutoDto>> GetProdutosAsync()
    {
        return await _produtoRepository.GetAsync();
    }

    public async Task PutProdutosAsync(ProdutoDto dto)
    {
        if (dto == null)
            throw new ArgumentNullException(nameof(dto));

        await _produtoRepository.UpdateAsync(dto);
    }
}