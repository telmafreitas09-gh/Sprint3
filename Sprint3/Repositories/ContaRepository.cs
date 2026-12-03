using Microsoft.EntityFrameworkCore;
using Sprint3.Data;
using Sprint3.Models;

namespace Sprint3.Repositories
{
    public class ContaRepository : IContaRepository
    {
        private readonly AppDbContext _context;

        public ContaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Conta>> ObterTodasAsync()
        {
            return await _context.Contas
                .Include(c => c.Cliente)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<Conta>> ObterPorClienteAsync(int clienteId)
        {
            return await _context.Contas
                .Include(c => c.Cliente)
                .Where(c => c.ClienteId == clienteId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Conta?> ObterPorIdAsync(int id)
        {
            return await _context.Contas
                .Include(c => c.Cliente)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Conta?> ObterPorNumeroAsync(string numeroConta)
        {
            return await _context.Contas
                .Include(c => c.Cliente)
                .FirstOrDefaultAsync(c => c.NumeroConta == numeroConta);
        }

        public async Task<bool> NumeroContaExisteAsync(string numeroConta)
        {
            return await _context.Contas
                .AnyAsync(c => c.NumeroConta == numeroConta);
        }

        public async Task AdicionarAsync(Conta conta)
        {
            await _context.Contas.AddAsync(conta);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Conta conta)
        {
            _context.Contas.Update(conta);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var conta = await _context.Contas.FindAsync(id);
            if (conta != null)
            {
                _context.Contas.Remove(conta);
                await _context.SaveChangesAsync();
            }
        }
    }
}