using System.ComponentModel.DataAnnotations;
using Vendinha.Models;
using Vendinha.Negocio;

namespace Vendinha.WinForms
{
    public partial class VendinhaForm : Form
    {
        private readonly VendinhaNegocio _negocio;
        private int _clienteId;
        private int _pagina = 1;
        private string _busca = "";
        private bool _carregando;
        public VendinhaForm(VendinhaNegocio negocio)
        {
            _negocio = negocio;
            InitializeComponent();
            Load += Janela_Load;
        }

        private void Janela_Load(object? sender, EventArgs e)
        {
            CarregarClientes();
        }

        private void CarregarClientes(int selecionarId = 0)
        {
            var lista = _negocio.Listar(_busca, _pagina, out int total);
            if (lista == null)
                return;
            int totalPaginas = total == 0 ? 1 : (total - 1) / 10 + 1;
            if (_pagina > totalPaginas)
            {
                _pagina = totalPaginas;
                lista = _negocio.Listar(_busca, _pagina, out total);
                if (lista == null)
                    return;
            }
            // Ignora mudanças de seleção durante a atualização da lista.
            _carregando = true;
            clientes.Rows.Clear();
            foreach (var cliente in lista)
                clientes.Rows.Add(cliente.Id, cliente.NomeCompleto, cliente.Cpf, cliente.Idade, cliente.TotalDividas);
            clientes.ClearSelection();
            _carregando = false;
            pagina.Text = $"Página {_pagina} de {totalPaginas} — {total} cliente(s)";
            anterior.Enabled = _pagina > 1;
            proxima.Enabled = _pagina < totalPaginas;
            LimparCampos();
            foreach (DataGridViewRow linha in clientes.Rows)
            {
                if ((int)linha.Cells[0].Value == selecionarId)
                    linha.Selected = true;
            }
        }

        private void LimparCampos()
        {
            _clienteId = 0;
            txtNome.Clear();
            txtCpf.Clear();
            txtEmail.Clear();
            nascimento.Value = DateTime.Today;
            nascimento.Checked = false;
            cadastro.Text = "Novo cliente — marque e escolha o nascimento";
            clienteDividas.Text = "Selecione um cliente para ver as dívidas";
            saldo.Text = "";
            dividas.Rows.Clear();
            excluir.Enabled = adicionar.Enabled = pagar.Enabled = false;
            valor.Enabled = false;
            salvar.Enabled = true;
        }

        private void ClienteSelecionado(object? sender, EventArgs e)
        {
            if (_carregando || clientes.SelectedRows.Count == 0)
                return;
            var cliente = _negocio.Obter((int)clientes.SelectedRows[0].Cells[0].Value);
            if (cliente == null)
            {
                CarregarClientes();
                return;
            }
            _clienteId = cliente.Id;
            txtNome.Text = cliente.NomeCompleto;
            txtCpf.Text = cliente.Cpf;
            txtEmail.Text = cliente.Email;
            bool dataNoCalendario = cliente.DataNascimento >= nascimento.MinDate && cliente.DataNascimento <= nascimento.MaxDate;
            nascimento.Value = dataNoCalendario ? cliente.DataNascimento : DateTime.Today;
            nascimento.Checked = dataNoCalendario;
            salvar.Enabled = dataNoCalendario;
            cadastro.Text = dataNoCalendario ? $"Editar cliente #{cliente.Id}" : $"Nascimento {cliente.DataNascimento:dd/MM/yyyy} fora do calendário; edição disponível pela API.";
            excluir.Enabled = adicionar.Enabled = valor.Enabled = true;
            clienteDividas.Text = "Dívidas de " + cliente.NomeCompleto;
            saldo.Text = $"Em aberto: {cliente.TotalDividas:C2}";
            var historico = _negocio.ListarDividas(_clienteId);
            dividas.Rows.Clear();
            if (historico != null)
                foreach (var divida in historico)
                    dividas.Rows.Add(divida.Id, divida.Valor, divida.Paga,
                        divida.DataCriacao.ToLocalTime(), divida.DataPagamento?.ToLocalTime());
            dividas.ClearSelection();
            pagar.Enabled = false;
        }

        private void DividaSelecionada(object? sender, EventArgs e)
        {
            pagar.Enabled = dividas.SelectedRows.Count > 0 && !(bool)dividas.SelectedRows[0].Cells[2].Value;
        }

        private void Novo_Click(object? sender, EventArgs e)
        {
            clientes.ClearSelection();
            LimparCampos();
            txtNome.Focus();
        }

        private void Salvar_Click(object? sender, EventArgs e)
        {
            var cliente = new Cliente { NomeCompleto = txtNome.Text, Cpf = txtCpf.Text, Email = txtEmail.Text,
                DataNascimento = nascimento.Checked ? nascimento.Value.Date : DateTime.MinValue };
            var salvo = _negocio.Salvar(cliente, out var erros, _clienteId);
            // Mostra os erros do cadastro em uma única mensagem.
            if (salvo == null)
                MostrarErros(erros);
            else
                CarregarClientes(salvo.Id);
        }

        private void MostrarErros(List<ValidationResult> erros)
        {
            string mensagem = "";
            foreach (var erro in erros)
                mensagem += erro.ErrorMessage + "\n";
            MessageBox.Show(this, mensagem.Trim(), "Confira os campos");
        }

        private void Excluir_Click(object? sender, EventArgs e)
        {
            if (_clienteId == 0 || MessageBox.Show(this, "Excluir este cliente e todas as suas dívidas?", "Excluir cliente",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;
            if (!_negocio.Excluir(_clienteId))
                MessageBox.Show(this, "Cliente não encontrado.");
            CarregarClientes();
        }

        private void Buscar_Click(object? sender, EventArgs e)
        {
            _busca = txtBusca.Text.Trim();
            _pagina = 1;
            CarregarClientes();
        }

        private void Pagina_Click(object? sender, EventArgs e)
        {
            _pagina += sender == proxima ? 1 : -1;
            CarregarClientes();
        }

        private void Adicionar_Click(object? sender, EventArgs e)
        {
            if (_clienteId == 0)
                return;
            var divida = _negocio.CriarDivida(_clienteId, valor.Value, out var erros);
            if (divida == null)
                MostrarErros(erros);
            else
                CarregarClientes(_clienteId);
        }

        private void Pagar_Click(object? sender, EventArgs e)
        {
            if (dividas.SelectedRows.Count == 0)
                return;
            var linha = dividas.SelectedRows[0];
            int dividaId = (int)linha.Cells[0].Value;
            decimal valorDivida = (decimal)linha.Cells[1].Value;
            bool paga = (bool)linha.Cells[2].Value;
            if (paga || MessageBox.Show(this, $"Confirmar o pagamento de {valorDivida:C2}?", "Pagamento",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;
            if (_negocio.PagarDivida(_clienteId, dividaId) == null)
                MessageBox.Show(this, "Dívida não encontrada.");
            CarregarClientes(_clienteId);
        }
    }
}
