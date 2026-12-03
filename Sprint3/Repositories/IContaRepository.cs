using Sprint3.Models;

namespace Sprint3.Repositories
{
    public interface IContaRepository
    {
        Task<IEnumerable<Conta>> ObterTodasAsync();
        Task<IEnumerable<Conta>> ObterPorClienteAsync(int clienteId);
        Task<Conta?> ObterPorIdAsync(int id);
        Task<Conta?> ObterPorNumeroAsync(string numeroConta);
        Task<bool> NumeroContaExisteAsync(string numeroConta);
        Task AdicionarAsync(Conta conta);
        Task AtualizarAsync(Conta conta);
        Task RemoverAsync(int id);
    }
}