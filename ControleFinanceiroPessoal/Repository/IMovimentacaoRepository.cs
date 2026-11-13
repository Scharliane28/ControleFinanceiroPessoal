
using ControleFinanceiro.Models;

namespace ControleFinanceiro.Repositories.Interfaces
{
    public interface IMovimentacaoRepository
    {
        Task<List<MovimentacaoFinanceira>> ListarTodas();

        Task<MovimentacaoFinanceira?> BuscarPorId(int id);

        Task Adicionar(MovimentacaoFinanceira movimentacao);

        Task Atualizar(MovimentacaoFinanceira movimentacao);

        Task Excluir(MovimentacaoFinanceira movimentacao);
    }
}
