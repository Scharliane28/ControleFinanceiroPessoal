
using ControleFinanceiro.Models;

namespace ControleFinanceiro.Services.Interfaces
{
    public interface IContaService
    {
        Task<List<Conta>> ListarTodas();

        Task<Conta?> BuscarPorId(int id);

        Task Adicionar(Conta conta);

        Task Atualizar(Conta conta);

        Task Excluir(int id);

        Task<decimal> CalcularSaldo(int contaId);
    }
}
