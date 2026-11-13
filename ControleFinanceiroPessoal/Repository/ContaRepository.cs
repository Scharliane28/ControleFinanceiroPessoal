
using Microsoft.EntityFrameworkCore;
using ControleFinanceiro.Data;
using ControleFinanceiro.Models;
using ControleFinanceiro.Repositories.Interfaces;

namespace ControleFinanceiro.Repositories
{
    public class ContaRepository : IContaRepository
    {
        private readonly AppDbContext _context;

        public ContaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Conta>> ListarTodas()
        {
            return await _context.Contas.ToListAsync();
        }

        public async Task<Conta?> BuscarPorId(int id)
        {
            return await _context.Contas
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task Adicionar(Conta conta)
        {
            await _context.Contas.AddAsync(conta);
            await _context.SaveChangesAsync();
        }

        public async Task Atualizar(Conta conta)
        {
            _context.Contas.Update(conta);
            await _context.SaveChangesAsync();
        }

        public async Task Excluir(Conta conta)
        {
            _context.Contas.Remove(conta);
            await _context.SaveChangesAsync();
        }
    }
}
