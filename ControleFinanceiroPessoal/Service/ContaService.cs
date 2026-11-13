
using ControleFinanceiro.Models;
using ControleFinanceiro.Repositories.Interfaces;
using ControleFinanceiro.Services.Interfaces;

namespace ControleFinanceiro.Services
{
    public class ContaService : IContaService
    {
        private readonly IContaRepository _repository;
        private readonly IMovimentacaoRepository _movimentacaoRepository;

        public ContaService(
            IContaRepository repository,
            IMovimentacaoRepository movimentacaoRepository)
        {
            _repository = repository;
            _movimentacaoRepository = movimentacaoRepository;
        }

        public async Task<List<Conta>> ListarTodas()
        {
            return await _repository.ListarTodas();
        }

        public async Task<Conta?> BuscarPorId(int id)
        {
            return await _repository.BuscarPorId(id);
        }

        public async Task Adicionar(Conta conta)
        {
            if (string.IsNullOrWhiteSpace(conta.Nome))
                throw new Exception("Informe o nome da conta.");

            await _repository.Adicionar(conta);
        }

        public async Task Atualizar(Conta conta)
        {
            if (string.IsNullOrWhiteSpace(conta.Nome))
                throw new Exception("Informe o nome da conta.");

            await _repository.Atualizar(conta);
        }

        public async Task Excluir(int id)
        {
            var conta = await _repository.BuscarPorId(id);

            if (conta == null)
                throw new Exception("Conta não encontrada.");

            var movimentacoes = await _movimentacaoRepository.ListarTodas();

            if (movimentacoes.Any(m => m.ContaId == id))
                throw new Exception("Não é possível excluir uma conta que possui movimentações.");

            await _repository.Excluir(conta);
        }

        public async Task<decimal> CalcularSaldo(int contaId)
        {
            var movimentacoes = await _movimentacaoRepository.ListarTodas();

            decimal receitas = movimentacoes
                .Where(m => m.ContaId == contaId && m.Tipo == "Receita")
                .Sum(m => m.Valor);

            decimal despesas = movimentacoes
                .Where(m => m.ContaId == contaId && m.Tipo == "Despesa")
                .Sum(m => m.Valor);

            return receitas - despesas;
        }
    }
}
