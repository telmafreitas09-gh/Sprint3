using System.ComponentModel.DataAnnotations;

namespace Sprint3.DTOs
{
    public class RegistrarClienteRequest
    {
        [Required] public string Nome { get; set; } = string.Empty;
        [Required] public string Cpf { get; set; } = string.Empty;
        [Required][EmailAddress] public string Email { get; set; } = string.Empty;
        [Required][MinLength(6)] public string Senha { get; set; } = string.Empty;
    }

    public class LoginRequest
    {
        [Required][EmailAddress] public string Email { get; set; } = string.Empty;
        [Required] public string Senha { get; set; } = string.Empty;
    }

    public class AtualizarClienteRequest
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "Formato de e-mail inválido.")]
        public string Email { get; set; } = string.Empty;
    }

    public class ClienteResponse
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Perfil { get; set; } = string.Empty;
    }

    public class AuthResponse
    {
        public string Token { get; set; } = string.Empty;
        public DateTime Expiracao { get; set; }
        public ClienteResponse Cliente { get; set; } = new();
    }
}