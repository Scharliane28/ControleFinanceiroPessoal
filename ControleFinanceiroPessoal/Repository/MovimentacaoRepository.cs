
using Microsoft.EntityFrameworkCore;
using ControleFinanceiro.Data;
using ControleFinanceiro.Models;
using ControleFinanceiro.Repositories.Interfaces;

namespace ControleFinanceiro.Repositories
{
    public class MovimentacaoRepository : IMovimentacaoRepository
    {
        private readonly AppDbContext _context;

        public MovimentacaoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<MovimentacaoFinanceira>> ListarTodas()
        {
            return await _context.Movimentacoes
                .Include(m => m.Conta)
                .Include(m => m.Categoria)
                .ToListAsync();
        }

        public async Task<MovimentacaoFinanceira?> BuscarPorId(int id)
        {
            return await _context.Movimentacoes
                .Include(m => m.Conta)
                .Include(m => m.Categoria)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task Adicionar(MovimentacaoFinanceira movimentacao)
        {
            await _context.Movimentacoes.AddAsync(movimentacao);
            await _context.SaveChangesAsync();
        }

        public async Task Atualizar(MovimentacaoFinanceira movimentacao)
        {
            _context.Movimentacoes.Update(movimentacao);
            await _context.SaveChangesAsync();
        }

        public async Task Excluir(MovimentacaoFinanceira movimentacao)
        {
            _context.Movimentacoes.Remove(movimentacao);
            await _context.SaveChangesAsync();
        }
    }
}
