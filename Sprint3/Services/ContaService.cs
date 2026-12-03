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

            var tipoFormatado = FormatarTipoConta(request.TipoConta);

            // Impede abrir mais de uma conta do mesmo tipo para o mesmo cliente
            var contasExistentes = await _contaRepo.ObterPorClienteAsync(clienteId);
            if (contasExistentes.Any(c => c.TipoConta.Equals(tipoFormatado, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Você já possui uma conta do tipo {tipoFormatado}.");

            decimal taxa = ObterTaxaPorTipo(request.TipoConta);

            string numeroGerado;
            do
            {
                numeroGerado = $"{Random.Shared.Next(10000, 99999)}-{Random.Shared.Next(0, 9)}";
            } while (await _contaRepo.NumeroContaExisteAsync(numeroGerado));

            var novaConta = new Conta
            {
                NumeroConta = numeroGerado,
                TipoConta = tipoFormatado,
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

        public async Task<IEnumerable<ContaResponse>> ListarTodasContasAsync()
        {
            var contas = await _contaRepo.ObterTodasAsync();
            return contas.Select(c => MapearResponse(c, c.Cliente?.Nome ?? string.Empty));
        }

        public async Task<IEnumerable<ContaResponse>> ListarContasDoClienteAsync(int clienteId)
        {
            var contas = await _contaRepo.ObterPorClienteAsync(clienteId);
            return contas.Select(c => MapearResponse(c, c.Cliente?.Nome ?? string.Empty));
        }

        public async Task<ContaResponse> AtualizarContaAsync(int contaId, int clienteId, AtualizarContaRequest request)
        {
            var conta = await _contaRepo.ObterPorIdAsync(contaId);
            if (conta == null)
                throw new KeyNotFoundException("Conta não encontrada.");

            if (conta.ClienteId != clienteId)
                throw new UnauthorizedAccessException("Você não tem permissão para alterar esta conta.");

            var tiposValidos = new[] { "Corrente", "Poupanca", "Empresarial" };
            if (!tiposValidos.Contains(request.TipoConta, StringComparer.OrdinalIgnoreCase))
                throw new InvalidOperationException("Tipo de conta inválido. Use: Corrente, Poupanca ou Empresarial.");

            var tipoFormatado = FormatarTipoConta(request.TipoConta);

            // Impede alterar o tipo da conta se o cliente já possuir outra conta desse mesmo tipo
            var contasExistentes = await _contaRepo.ObterPorClienteAsync(clienteId);
            if (contasExistentes.Any(c => c.Id != contaId && c.TipoConta.Equals(tipoFormatado, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Você já possui outra conta do tipo {tipoFormatado}.");

            conta.TipoConta = tipoFormatado;
            conta.TaxaSaque = ObterTaxaPorTipo(request.TipoConta);

            await _contaRepo.AtualizarAsync(conta);

            return MapearResponse(conta, conta.Cliente?.Nome ?? string.Empty);
        }

        public async Task RemoverContaAsync(int contaId, int clienteId)
        {
            var conta = await _contaRepo.ObterPorIdAsync(contaId);
            if (conta == null)
                throw new KeyNotFoundException("Conta não encontrada.");

            if (conta.ClienteId != clienteId)
                throw new UnauthorizedAccessException("Você não tem permissão para encerrar esta conta.");

            if (conta.Saldo != 0)
                throw new InvalidOperationException("Não é possível encerrar uma conta com saldo diferente de zero. Realize o saque ou transferência antes.");

            await _contaRepo.RemoverAsync(contaId);
        }

        private static decimal ObterTaxaPorTipo(string tipoConta) => tipoConta.Trim().ToLower() switch
        {
            "poupanca" => 0.00m,
            "empresarial" => 5.00m,
            _ => 2.50m
        };

        private static string FormatarTipoConta(string tipoConta)
        {
            var limpo = tipoConta.Trim();
            return char.ToUpper(limpo[0]) + limpo[1..].ToLower();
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