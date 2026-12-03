using System.Security.Cryptography;
using System.Text;
using Sprint3.DTOs;
using Sprint3.Models;
using Sprint3.Repositories;

namespace Sprint3.Services
{
    public class ClienteService
    {
        private readonly IClienteRepository _clienteRepo;
        private readonly TokenService _tokenService;

        public ClienteService(IClienteRepository clienteRepo, TokenService tokenService)
        {
            _clienteRepo = clienteRepo;
            _tokenService = tokenService;
        }

        public async Task<ClienteResponse> RegistrarAsync(RegistrarClienteRequest request)
        {
            var emailNormalizado = request.Email.Trim().ToLower();
            var cpfLimpo = request.Cpf.Trim();

            if (await _clienteRepo.ObterPorEmailAsync(emailNormalizado) != null)
                throw new InvalidOperationException("Já existe um cliente cadastrado com este e-mail.");

            if (await _clienteRepo.CpfExisteAsync(cpfLimpo))
                throw new InvalidOperationException("Já existe um cliente cadastrado com este CPF.");

            var cliente = new Cliente
            {
                Nome = request.Nome.Trim(),
                Cpf = cpfLimpo,
                Email = emailNormalizado,
                Senha = GerarHashSenha(request.Senha)
            };

            await _clienteRepo.AdicionarAsync(cliente);

            return new ClienteResponse
            {
                Id = cliente.Id,
                Nome = cliente.Nome,
                Cpf = cliente.Cpf,
                Email = cliente.Email,
                Perfil = cliente.Perfil
            };
        }

        public async Task<AuthResponse> AutenticarAsync(LoginRequest request)
        {
            var cliente = await _clienteRepo.ObterPorEmailAsync(request.Email.Trim().ToLower());
            if (cliente == null || cliente.Senha != GerarHashSenha(request.Senha))
                throw new UnauthorizedAccessException("E-mail ou senha inválidos.");

            var (token, expiracao) = _tokenService.GerarToken(cliente);

            return new AuthResponse
            {
                Token = token,
                Expiracao = expiracao,
                Cliente = new ClienteResponse
                {
                    Id = cliente.Id,
                    Nome = cliente.Nome,
                    Cpf = cliente.Cpf,
                    Email = cliente.Email,
                    Perfil = cliente.Perfil
                }
            };
        }

        public async Task<ClienteResponse> AtualizarAsync(int clienteId, AtualizarClienteRequest request)
        {
            var cliente = await _clienteRepo.ObterPorIdAsync(clienteId);
            if (cliente == null)
                throw new KeyNotFoundException("Cliente não encontrado.");

            var emailNormalizado = request.Email.Trim().ToLower();
            var clienteComMesmoEmail = await _clienteRepo.ObterPorEmailAsync(emailNormalizado);
            if (clienteComMesmoEmail != null && clienteComMesmoEmail.Id != clienteId)
                throw new InvalidOperationException("Este e-mail já está em uso por outro cliente.");

            cliente.Nome = request.Nome.Trim();
            cliente.Email = emailNormalizado;

            await _clienteRepo.AtualizarAsync(cliente);

            return new ClienteResponse
            {
                Id = cliente.Id,
                Nome = cliente.Nome,
                Cpf = cliente.Cpf,
                Email = cliente.Email,
                Perfil = cliente.Perfil
            };
        }

        public async Task RemoverAsync(int clienteId)
        {
            var cliente = await _clienteRepo.ObterPorIdAsync(clienteId);
            if (cliente == null)
                throw new KeyNotFoundException("Cliente não encontrado.");

            if (cliente.Contas != null && cliente.Contas.Any(c => c.Saldo != 0))
                throw new InvalidOperationException("Não é possível excluir o cadastro enquanto houver contas com saldo diferente de zero.");

            await _clienteRepo.RemoverAsync(clienteId);
        }

        private static string GerarHashSenha(string senha)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(senha));
            return Convert.ToHexString(bytes);
        }
    }
}