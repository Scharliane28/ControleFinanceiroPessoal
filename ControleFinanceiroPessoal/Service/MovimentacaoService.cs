
using ControleFinanceiro.Models;
using ControleFinanceiro.Repositories.Interfaces;
using ControleFinanceiro.Services.Interfaces;

namespace ControleFinanceiro.Services
{
    public class MovimentacaoService : IMovimentacaoService
    {
        private readonly IMovimentacaoRepository _repository;
        private readonly IContaRepository _contaRepository;
        private readonly ICategoriaRepository _categoriaRepository;

        public MovimentacaoService(
            IMovimentacaoRepository repository,
            IContaRepository contaRepository,
            ICategoriaRepository categoriaRepository)
        {
            _repository = repository;
            _contaRepository = contaRepository;
            _categoriaRepository = categoriaRepository;
        }

        public async Task<List<MovimentacaoFinanceira>> ListarTodas()
        {
            return await _repository.ListarTodas();
        }

        public async Task<MovimentacaoFinanceira?> BuscarPorId(int id)
        {
            return await _repository.BuscarPorId(id);
        }

        public async Task Adicionar(MovimentacaoFinanceira movimentacao)
        {
            await Validar(movimentacao);
            await _repository.Adicionar(movimentacao);
        }

        public async Task Atualizar(MovimentacaoFinanceira movimentacao)
        {
            await Validar(movimentacao);
            await _repository.Atualizar(movimentacao);
        }

        public async Task Excluir(int id)
        {
            var movimentacao = await _repository.BuscarPorId(id);

            if (movimentacao == null)
                throw new Exception("Movimentação não encontrada.");

            await _repository.Excluir(movimentacao);
        }

        private async Task Validar(MovimentacaoFinanceira movimentacao)
        {
            if (movimentacao.Valor <= 0)
                throw new Exception("O valor deve ser maior que zero.");

            if (movimentacao.Tipo != "Receita" &&
                movimentacao.Tipo != "Despesa")
                throw new Exception("Tipo de movimentação inválido.");

            if (await _contaRepository.BuscarPorId(movimentacao.ContaId) == null)
                throw new Exception("Conta não encontrada.");

            if (await _categoriaRepository.BuscarPorId(movimentacao.CategoriaId) == null)
                throw new Exception("Categoria não encontrada.");
        }
    }
}
