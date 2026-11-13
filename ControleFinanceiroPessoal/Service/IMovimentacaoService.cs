
using ControleFinanceiro.Models;

namespace ControleFinanceiro.Services.Interfaces
{
    public interface IMovimentacaoService
    {
        Task<List<MovimentacaoFinanceira>> ListarTodas();

        Task<MovimentacaoFinanceira?> BuscarPorId(int id);

        Task Adicionar(MovimentacaoFinanceira movimentacao);

        Task Atualizar(MovimentacaoFinanceira movimentacao);

        Task Excluir(int id);
    }
}
