using Vendinha.WinForms.Models;

namespace Vendinha.WinForms
{
    public partial class DividasForm : Form
    {
        private readonly VendinhaApi _api;
        private readonly int _clienteId;

        public DividasForm(VendinhaApi api, int clienteId, string nome)
        {
            _api = api;
            _clienteId = clienteId;
            InitializeComponent();
            lblCliente.Text = nome;
        }

        private async void DividasForm_Load(object? sender, EventArgs e)
        {
            await Executar(CarregarDividas);
        }

        private async Task CarregarDividas()
        {
            var dividas = await _api.ListarDividas(_clienteId);
            foreach (var divida in dividas)
            {
                divida.DataCriacao = divida.DataCriacao.ToLocalTime();
                divida.DataPagamento = divida.DataPagamento?.ToLocalTime();
            }
            dgvDividas.DataSource = dividas;
            dgvDividas.ClearSelection();
            btnPagar.Enabled = false;
        }

        private void dgvDividas_SelectionChanged(object? sender, EventArgs e)
        {
            btnPagar.Enabled = dgvDividas.SelectedRows.Count > 0
                && dgvDividas.SelectedRows[0].DataBoundItem is Divida divida && !divida.Paga;
        }

        private async void btnAdicionar_Click(object? sender, EventArgs e)
        {
            await Executar(async () =>
            {
                await _api.CriarDivida(_clienteId, nudValor.Value);
                nudValor.Value = 0.01m;
                await CarregarDividas();
            });
        }

        private async void btnPagar_Click(object? sender, EventArgs e)
        {
            if (dgvDividas.SelectedRows.Count == 0)
                return;
            var divida = (Divida)dgvDividas.SelectedRows[0].DataBoundItem;
            if (divida.Paga)
                return;
            if (MessageBox.Show(this, $"Confirmar o pagamento de {divida.Valor:C2}?", "Pagamento",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;
            await Executar(async () =>
            {
                await _api.PagarDivida(_clienteId, divida.Id);
                await CarregarDividas();
            });
        }

        private async void btnAtualizar_Click(object? sender, EventArgs e)
        {
            await Executar(CarregarDividas);
        }

        private void btnFechar_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private async Task Executar(Func<Task> operacao)
        {
            Enabled = false;
            UseWaitCursor = true;
            try
            {
                await operacao();
            }
            catch (HttpRequestException)
            {
                MessageBox.Show(this, "Não foi possível conectar à API. Verifique se Vendinha.Api está em execução e clique em Atualizar.", "Conexão");
            }
            catch (TaskCanceledException)
            {
                MessageBox.Show(this, "A API demorou para responder. Tente atualizar a lista novamente.", "Conexão");
            }
            catch (InvalidOperationException erro)
            {
                MessageBox.Show(this, erro.Message, "Aviso");
            }
            finally
            {
                Enabled = true;
                UseWaitCursor = false;
            }
        }
    }
}
