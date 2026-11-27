using Sprint3.Models;

namespace Sprint3.Repositories
{
    public interface ITransacaoRepository
    {
        Task<IEnumerable<Transacao>> ObterExtratoPorContaAsync(int contaId);
        Task RegistrarAsync(Transacao transacao);
    }
}