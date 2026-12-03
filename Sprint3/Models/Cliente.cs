using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sprint3.Models
{
    public class Cliente
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [MaxLength(14)]
        public string Cpf { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [JsonIgnore]
        public string Senha { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Perfil { get; set; } = "Cliente";

        [JsonIgnore]
        public ICollection<Conta> Contas { get; set; } = new List<Conta>();
    }
}