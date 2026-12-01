using System.ComponentModel.DataAnnotations;

namespace Sprint3.DTOs
{
    public class AbrirContaRequest
    {
        [Required]
        public string TipoConta { get; set; } = "Corrente"; // Corrente, Poupanca ou Empresarial
        public decimal DepositoInicial { get; set; } = 0.00m;
    }

    public class AtualizarContaRequest
    {
        [Required(ErrorMessage = "O tipo de conta é obrigatório (Corrente, Poupanca ou Empresarial).")]
        public string TipoConta { get; set; } = string.Empty;
    }

    public class ContaResponse
    {
        public int Id { get; set; }
        public string NumeroConta { get; set; } = string.Empty;
        public string TipoConta { get; set; } = string.Empty;
        public decimal Saldo { get; set; }
        public decimal TaxaSaque { get; set; }
        public string Titular { get; set; } = string.Empty;
    }
}