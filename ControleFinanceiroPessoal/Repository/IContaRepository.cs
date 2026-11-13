
using ControleFinanceiro.Models;

namespace ControleFinanceiro.Repositories.Interfaces
{
    public interface IContaRepository
    {
        Task<List<Conta>> ListarTodas();

        Task<Conta?> BuscarPorId(int id);

        Task Adicionar(Conta conta);

        Task Atualizar(Conta conta);

        Task Excluir(Conta conta);
    }
}
