
using ControleFinanceiro.Models;

namespace ControleFinanceiro.Services.Interfaces
{
    public interface ICategoriaService
    {
        Task<List<Categoria>> ListarTodas();

        Task<Categoria?> BuscarPorId(int id);

        Task Adicionar(Categoria categoria);

        Task Atualizar(Categoria categoria);

        Task Excluir(int id);
    }
}
