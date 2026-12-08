using System.Globalization;
using Vendinha.WinForms.Models;

namespace Vendinha.WinForms
{
    public partial class ClientesForm : Form
    {
        private readonly VendinhaApi _api;
        private int _clienteId;
        private int _pagina = 1;
        private string _busca = "";

        public ClientesForm(VendinhaApi api)
        {
            _api = api;
            InitializeComponent();
        }

        private async void ClientesForm_Load(object? sender, EventArgs e)
        {
            await Executar(CarregarClientes);
        }

        private async Task CarregarClientes()
        {
            var resultado = await _api.ListarClientes(_busca, _pagina);
            if (_pagina > 1 && resultado.Clientes.Count == 0)
            {
                _pagina = Math.Max(1, resultado.TotalPaginas);
                resultado = await _api.ListarClientes(_busca, _pagina);
            }
            dgvClientes.DataSource = resultado.Clientes;
            lblPagina.Text = $"Página {_pagina} de {Math.Max(1, resultado.TotalPaginas)} — {resultado.TotalClientes} cliente(s)";
            btnAnterior.Enabled = _pagina > 1;
            btnProxima.Enabled = _pagina < resultado.TotalPaginas;
            LimparCampos();
        }

        private void LimparCampos()
        {
            _clienteId = 0;
            dgvClientes.ClearSelection();
            txtNome.Clear();
            txtCpf.Clear();
            txtEmail.Clear();
            txtNascimento.Clear();
            lblCadastro.Text = "Novo cliente";
            btnExcluir.Enabled = false;
            btnDividas.Enabled = false;
        }

        private void dgvClientes_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0)
                return;
            if (dgvClientes.SelectedRows[0].DataBoundItem is not Cliente cliente)
                return;
            _clienteId = cliente.Id;
            txtNome.Text = cliente.NomeCompleto;
            txtCpf.Text = cliente.Cpf;
            txtEmail.Text = cliente.Email;
            txtNascimento.Text = cliente.DataNascimento.ToString("dd/MM/yyyy");
            lblCadastro.Text = $"Editar cliente #{cliente.Id}";
            btnExcluir.Enabled = true;
            btnDividas.Enabled = true;
        }

        private void btnNovo_Click(object? sender, EventArgs e)
        {
            LimparCampos();
            txtNome.Focus();
        }

        private async void btnSalvar_Click(object? sender, EventArgs e)
        {
            await Executar(async () =>
            {
                if (!DateOnly.TryParseExact(txtNascimento.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var nascimento))
                    throw new InvalidOperationException("Informe o nascimento no formato dia/mês/ano.");
                await _api.SalvarCliente(_clienteId, txtNome.Text, txtCpf.Text,
                    nascimento, txtEmail.Text);
                LimparCampos();
                await CarregarClientes();
            });
        }

        private async void btnExcluir_Click(object? sender, EventArgs e)
        {
            if (_clienteId == 0)
                return;
            var confirmacao = MessageBox.Show(this, "Excluir este cliente e todas as suas dívidas?",
                "Excluir cliente", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (confirmacao == DialogResult.Yes)
            {
                await Executar(async () =>
                {
                    await _api.ExcluirCliente(_clienteId);
                    LimparCampos();
                    await CarregarClientes();
                });
            }
        }

        private async void btnBuscar_Click(object? sender, EventArgs e)
        {
            await Executar(async () =>
            {
                _busca = txtBusca.Text.Trim();
                _pagina = 1;
                await CarregarClientes();
            });
        }

        private async void btnAnterior_Click(object? sender, EventArgs e)
        {
            await Executar(async () => { _pagina--; await CarregarClientes(); });
        }

        private async void btnProxima_Click(object? sender, EventArgs e)
        {
            await Executar(async () => { _pagina++; await CarregarClientes(); });
        }

        private async void btnDividas_Click(object? sender, EventArgs e)
        {
            if (_clienteId == 0)
                return;
            using (var janela = new DividasForm(_api, _clienteId, txtNome.Text))
            {
                janela.ShowDialog(this);
            }
            await Executar(CarregarClientes);
        }

        private async Task Executar(Func<Task> operacao)
        {
            int paginaAnterior = _pagina;
            string buscaAnterior = _busca;
            Enabled = false;
            UseWaitCursor = true;
            try
            {
                await operacao();
            }
            catch (HttpRequestException)
            {
                _pagina = paginaAnterior;
                _busca = buscaAnterior;
                MessageBox.Show(this, "Não foi possível conectar à API. Inicie o projeto Vendinha.Api e clique em Buscar para tentar novamente.", "Conexão");
            }
            catch (TaskCanceledException)
            {
                _pagina = paginaAnterior;
                _busca = buscaAnterior;
                MessageBox.Show(this, "A API demorou para responder. Verifique se ela está em execução.", "Conexão");
            }
            catch (InvalidOperationException erro)
            {
                _pagina = paginaAnterior;
                _busca = buscaAnterior;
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
