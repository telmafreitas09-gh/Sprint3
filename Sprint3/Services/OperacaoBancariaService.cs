using Sprint3.Data;
using Sprint3.DTOs;
using Sprint3.Models;
using Sprint3.Repositories;

namespace Sprint3.Services
{
    public class OperacaoBancariaService
    {
        private readonly IContaRepository _contaRepo;
        private readonly ITransacaoRepository _transacaoRepo;
        private readonly AppDbContext _context;

        public OperacaoBancariaService(
            IContaRepository contaRepo,
            ITransacaoRepository transacaoRepo,
            AppDbContext context)
        {
            _contaRepo = contaRepo;
            _transacaoRepo = transacaoRepo;
            _context = context;
        }

        public async Task<ContaResponse> DepositarAsync(int clienteId, MovimentacaoRequest request)
        {
            var conta = await ValidarPropriedadeContaAsync(clienteId, request.ContaId);

            conta.Saldo += request.Valor;
            await _contaRepo.AtualizarAsync(conta);

            await _transacaoRepo.RegistrarAsync(new Transacao
            {
                TipoTransacao = "Deposito",
                Valor = request.Valor,
                ContaId = conta.Id,
                DataTransacao = DateTime.Now
            });

            return new ContaResponse
            {
                Id = conta.Id,
                NumeroConta = conta.NumeroConta,
                TipoConta = conta.TipoConta,
                Saldo = conta.Saldo,
                TaxaSaque = conta.TaxaSaque,
                Titular = conta.Cliente?.Nome ?? string.Empty
            };
        }

        public async Task<ContaResponse> SacarAsync(int clienteId, MovimentacaoRequest request)
        {
            var conta = await ValidarPropriedadeContaAsync(clienteId, request.ContaId);

            decimal totalDebito = request.Valor + conta.TaxaSaque;
            if (conta.Saldo < totalDebito)
                throw new InvalidOperationException($"Saldo insuficiente. Valor solicitado + taxa ({conta.TaxaSaque:C2}) excede o saldo disponível.");

            conta.Saldo -= totalDebito;
            await _contaRepo.AtualizarAsync(conta);

            await _transacaoRepo.RegistrarAsync(new Transacao
            {
                TipoTransacao = "Saque",
                Valor = totalDebito,
                ContaId = conta.Id,
                DataTransacao = DateTime.Now
            });

            return new ContaResponse
            {
                Id = conta.Id,
                NumeroConta = conta.NumeroConta,
                TipoConta = conta.TipoConta,
                Saldo = conta.Saldo,
                TaxaSaque = conta.TaxaSaque,
                Titular = conta.Cliente?.Nome ?? string.Empty
            };
        }

        public async Task TransferirAsync(int clienteId, TransferenciaRequest request)
        {
            var origem = await ValidarPropriedadeContaAsync(clienteId, request.ContaOrigemId);
            var numeroDestino = request.NumeroContaDestino.Trim();

            if (origem.NumeroConta == numeroDestino)
                throw new InvalidOperationException("Não é possível transferir para a mesma conta de origem.");

            var destino = await _contaRepo.ObterPorNumeroAsync(numeroDestino)
                ?? throw new KeyNotFoundException("Conta de destino não encontrada.");

            if (origem.Saldo < request.Valor)
                throw new InvalidOperationException("Saldo insuficiente para realizar a transferência.");

            using var dbTransaction = await _context.Database.BeginTransactionAsync();
            try
            {
                origem.Saldo -= request.Valor;
                destino.Saldo += request.Valor;

                await _contaRepo.AtualizarAsync(origem);
                await _contaRepo.AtualizarAsync(destino);

                await _transacaoRepo.RegistrarAsync(new Transacao
                {
                    TipoTransacao = "Transferencia Env.",
                    Valor = request.Valor,
                    ContaId = origem.Id,
                    DataTransacao = DateTime.Now
                });

                await _transacaoRepo.RegistrarAsync(new Transacao
                {
                    TipoTransacao = "Transferencia Rec.",
                    Valor = request.Valor,
                    ContaId = destino.Id,
                    DataTransacao = DateTime.Now
                });

                await dbTransaction.CommitAsync();
            }
            catch
            {
                await dbTransaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<ExtratoResponse>> ConsultarExtratoAsync(int clienteId, int contaId)
        {
            await ValidarPropriedadeContaAsync(clienteId, contaId);
            var historico = await _transacaoRepo.ObterExtratoPorContaAsync(contaId);

            return historico.Select(t => new ExtratoResponse
            {
                Id = t.Id,
                TipoTransacao = t.TipoTransacao,
                Valor = t.Valor,
                DataTransacao = t.DataTransacao
            });
        }

        private async Task<Conta> ValidarPropriedadeContaAsync(int clienteId, int contaId)
        {
            var conta = await _contaRepo.ObterPorIdAsync(contaId)
                ?? throw new KeyNotFoundException("Conta não encontrada.");

            if (conta.ClienteId != clienteId)
                throw new UnauthorizedAccessException("Você não tem permissão para movimentar esta conta.");

            return conta;
        }
    }
}
