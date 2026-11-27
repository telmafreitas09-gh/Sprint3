using Sprint3.Models;

namespace Sprint3.Repositories
{
    public interface IClienteRepository
    {
        Task<IEnumerable<Cliente>> ObterTodosAsync();
        Task<Cliente?> ObterPorIdAsync(int id);
        Task<Cliente?> ObterPorEmailAsync(string email);
        Task<bool> CpfExisteAsync(string cpf);
        Task AdicionarAsync(Cliente cliente);
        Task AtualizarAsync(Cliente cliente);
        Task RemoverAsync(int id);
    }
}