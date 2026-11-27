using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sprint3.Models
{
    public class Transacao
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string TipoTransacao { get; set; } = string.Empty; // Deposito ou Saque

        [Required]
        [Column(TypeName = "decimal(15,2)")]
        public decimal Valor { get; set; }

        public DateTime DataTransacao { get; set; } = DateTime.Now;

        public int ContaId { get; set; }

        [ForeignKey("ContaId")]
        [JsonIgnore]
        public Conta? Conta { get; set; }
    }
}