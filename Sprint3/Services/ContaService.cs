using Sprint3.DTOs;
using Sprint3.Models;
using Sprint3.Repositories;

namespace Sprint3.Services
{
    public class ContaService
    {
        private readonly IContaRepository _contaRepo;
        private readonly IClienteRepository _clienteRepo;
        private readonly ITransacaoRepository _transacaoRepo;

        public ContaService(
            IContaRepository contaRepo,
            IClienteRepository clienteRepo,
            ITransacaoRepository transacaoRepo)
        {
            _contaRepo = contaRepo;
            _clienteRepo = clienteRepo;
            _transacaoRepo = transacaoRepo;
        }

        public async Task<ContaResponse> AbrirContaAsync(int clienteId, AbrirContaRequest request)
        {
            var cliente = await _clienteRepo.ObterPorIdAsync(clienteId)
                ?? throw new KeyNotFoundException("Cliente não encontrado.");

            var tiposValidos = new[] { "Corrente", "Poupanca", "Empresarial" };
            if (!tiposValidos.Contains(request.TipoConta, StringComparer.OrdinalIgnoreCase))
                throw new InvalidOperationException("Tipo de conta inválido. Use: Corrente, Poupanca ou Empresarial.");

            decimal taxa = request.TipoConta.ToLower() switch
            {
                "poupanca" => 0.00m,
                "empresarial" => 5.00m,
                _ => 2.50m
            };

            string numeroGerado;
            do
            {
                numeroGerado = $"{Random.Shared.Next(10000, 99999)}-{Random.Shared.Next(0, 9)}";
            } while (await _contaRepo.NumeroContaExisteAsync(numeroGerado));

            var novaConta = new Conta
            {
                NumeroConta = numeroGerado,
                TipoConta = char.ToUpper(request.TipoConta[0]) + request.TipoConta[1..].ToLower(),
                Saldo = request.DepositoInicial > 0 ? request.DepositoInicial : 0.00m,
                TaxaSaque = taxa,
                ClienteId = cliente.Id
            };

            await _contaRepo.AdicionarAsync(novaConta);

            if (request.DepositoInicial > 0)
            {
                await _transacaoRepo.RegistrarAsync(new Transacao
                {
                    TipoTransacao = "Deposito Inicial",
                    Valor = request.DepositoInicial,
                    ContaId = novaConta.Id,
                    DataTransacao = DateTime.Now
                });
            }

            return MapearResponse(novaConta, cliente.Nome);
        }

        public async Task<IEnumerable<ContaResponse>> ListarContasDoClienteAsync(int clienteId)
        {
            var contas = await _contaRepo.ObterPorClienteAsync(clienteId);
            return contas.Select(c => MapearResponse(c, c.Cliente?.Nome ?? string.Empty));
        }

        private static ContaResponse MapearResponse(Conta c, string titular) => new()
        {
            Id = c.Id,
            NumeroConta = c.NumeroConta,
            TipoConta = c.TipoConta,
            Saldo = c.Saldo,
            TaxaSaque = c.TaxaSaque,
            Titular = titular
        };
    }
}
