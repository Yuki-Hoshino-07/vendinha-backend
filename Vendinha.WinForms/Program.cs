using Microsoft.Data.Sqlite;
using Vendinha.Dados;
using Vendinha.Negocio;

namespace Vendinha.WinForms
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            try
            {
                var banco = new BancoDados();
                banco.CriarTabelas();
                Application.Run(new VendinhaForm(new VendinhaNegocio(banco)));
            }
            catch (SqliteException erro)
            {
                MessageBox.Show("Não foi possível acessar o banco. " + erro.Message, "Erro");
            }
        }

    }
}
