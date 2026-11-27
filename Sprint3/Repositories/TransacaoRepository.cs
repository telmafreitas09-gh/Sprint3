using Microsoft.EntityFrameworkCore;
using Sprint3.Data;
using Sprint3.Models;

namespace Sprint3.Repositories
{
    public class TransacaoRepository : ITransacaoRepository
    {
        private readonly AppDbContext _context;

        public TransacaoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Transacao>> ObterExtratoPorContaAsync(int contaId)
        {
            return await _context.Transacoes
                .Where(t => t.ContaId == contaId)
                .OrderByDescending(t => t.DataTransacao)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task RegistrarAsync(Transacao transacao)
        {
            await _context.Transacoes.AddAsync(transacao);
            await _context.SaveChangesAsync();
        }
    }
}