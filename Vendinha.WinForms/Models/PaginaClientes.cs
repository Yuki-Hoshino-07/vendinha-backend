namespace Vendinha.WinForms.Models
{
    public class PaginaClientes
    {
        public int Pagina { get; set; }
        public int TotalClientes { get; set; }
        public int TotalPaginas { get; set; }
        public List<Cliente> Clientes { get; set; } = new List<Cliente>();
    }
}
