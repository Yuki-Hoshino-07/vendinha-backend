namespace Vendinha.WinForms.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public string NomeCompleto { get; set; } = "";
        public string Cpf { get; set; } = "";
        public DateOnly DataNascimento { get; set; }
        public int Idade { get; set; }
        public string? Email { get; set; }
        public decimal TotalDividas { get; set; }
    }
}
