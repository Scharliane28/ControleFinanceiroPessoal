
using ControleFinanceiro.Models;

namespace ControleFinanceiro.Repositories.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<List<Categoria>> ListarTodas();

        Task<Categoria?> BuscarPorId(int id);

        Task Adicionar(Categoria categoria);

        Task Atualizar(Categoria categoria);

        Task Excluir(Categoria categoria);
    }
}
