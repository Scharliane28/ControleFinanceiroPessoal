
using ControleFinanceiro.Models;
using ControleFinanceiro.Repositories.Interfaces;
using ControleFinanceiro.Services.Interfaces;

namespace ControleFinanceiro.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _repository;
        private readonly IMovimentacaoRepository _movimentacaoRepository;

        public CategoriaService(
            ICategoriaRepository repository,
            IMovimentacaoRepository movimentacaoRepository)
        {
            _repository = repository;
            _movimentacaoRepository = movimentacaoRepository;
        }

        public async Task<List<Categoria>> ListarTodas()
        {
            return await _repository.ListarTodas();
        }

        public async Task<Categoria?> BuscarPorId(int id)
        {
            return await _repository.BuscarPorId(id);
        }

        public async Task Adicionar(Categoria categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.Nome))
                throw new Exception("Informe o nome da categoria.");

            await _repository.Adicionar(categoria);
        }

        public async Task Atualizar(Categoria categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.Nome))
                throw new Exception("Informe o nome da categoria.");

            await _repository.Atualizar(categoria);
        }

        public async Task Excluir(int id)
        {
            var categoria = await _repository.BuscarPorId(id);

            if (categoria == null)
                throw new Exception("Categoria não encontrada.");

            var movimentacoes = await _movimentacaoRepository.ListarTodas();

            if (movimentacoes.Any(m => m.CategoriaId == id))
                throw new Exception("Não é possível excluir uma categoria que possui movimentações.");

            await _repository.Excluir(categoria);
        }
    }
}
