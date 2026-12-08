using System.Globalization;

namespace Vendinha.WinForms
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("pt-BR");
            CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("pt-BR");
            ApplicationConfiguration.Initialize();
            using (var api = new VendinhaApi())
            {
                Application.Run(new ClientesForm(api));
            }
        }
    }
}
