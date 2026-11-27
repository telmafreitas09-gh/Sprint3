using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Sprint3.Models
{
    public class Conta
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string NumeroConta { get; set; } = string.Empty;

        [Column(TypeName = "decimal(15,2)")]
        public decimal Saldo { get; set; } = 0.00m;

        [Required]
        [MaxLength(20)]
        public string TipoConta { get; set; } = "Corrente"; // Corrente, Poupanca ou Empresarial

        [Column(TypeName = "decimal(10,2)")]
        public decimal TaxaSaque { get; set; } = 2.50m;

        public int ClienteId { get; set; }

        [ForeignKey("ClienteId")]
        [JsonIgnore]
        public Cliente? Cliente { get; set; }

        [JsonIgnore]
        public ICollection<Transacao> Transacoes { get; set; } = new List<Transacao>();
    }
}