using System.ComponentModel.DataAnnotations;

namespace Sprint3.DTOs
{
    public class MovimentacaoRequest
    {
        [Required] public int ContaId { get; set; }
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero.")]
        public decimal Valor { get; set; }
    }

    public class TransferenciaRequest
    {
        [Required] public int ContaOrigemId { get; set; }
        [Required] public string NumeroContaDestino { get; set; } = string.Empty;
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero.")]
        public decimal Valor { get; set; }
    }

    public class ExtratoResponse
    {
        public int Id { get; set; }
        public string TipoTransacao { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public DateTime DataTransacao { get; set; }
    }
}