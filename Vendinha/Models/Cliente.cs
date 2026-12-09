using System.ComponentModel.DataAnnotations;

namespace Vendinha.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Informe o nome completo.")]
        [StringLength(150, ErrorMessage = "O nome deve ter até 150 caracteres.")]
        public string NomeCompleto { get; set; } = "";
        [Required(ErrorMessage = "Informe um CPF válido.")]
        [RegularExpression(@"^([0-9]{11}|[0-9]{3}\.[0-9]{3}\.[0-9]{3}-[0-9]{2})$", ErrorMessage = "Informe um CPF válido.")]
        public string Cpf { get; set; } = "";
        public DateTime DataNascimento { get; set; }
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [StringLength(254, ErrorMessage = "O e-mail deve ter até 254 caracteres.")]
        public string? Email { get; set; }
        public decimal TotalDividas { get; set; }

        public int Idade
        {
            get
            {
                var hoje = DateTime.Today;
                int idade = hoje.Year - DataNascimento.Year;
                if (DataNascimento.Date.AddYears(idade) > hoje)
                    idade--;
                return idade;
            }
        }

    }
}
