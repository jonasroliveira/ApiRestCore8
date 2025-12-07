using System.Data;
using API.DTOs;
using Dapper;

namespace API.Repositories;

public class ProdutoRepository : IProdutoRepository
{
    private readonly IDbConnection _connection;

    public ProdutoRepository(IDbConnection connection)
    {
        _connection = connection;
    }

    public async Task<List<ProdutoDto>> GetAsync()
    {
        var result = await _connection.QueryAsync<ProdutoDto>("sp_Produtos_Listar", commandType: CommandType.StoredProcedure);
        return result.ToList();
    }

    public async Task UpdateAsync(ProdutoDto dto)
    {
        await _connection.ExecuteAsync( "sp_Produtos_Atualizar", new
            {
                dto.Id,
                dto.Produto,
                dto.Descricao,
                dto.Valor,
                dto.Obs
            },
            commandType: CommandType.StoredProcedure
        );
    }
}