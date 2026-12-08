namespace Vendinha.WinForms
{
    partial class ClientesForm
    {
        private TextBox txtBusca = new TextBox();
        private Button btnBuscar = new Button();
        private DataGridView dgvClientes = new DataGridView();
        private Button btnAnterior = new Button();
        private Button btnProxima = new Button();
        private Label lblPagina = new Label();
        private Label lblCadastro = new Label();
        private TextBox txtNome = new TextBox();
        private TextBox txtCpf = new TextBox();
        private TextBox txtEmail = new TextBox();
        private MaskedTextBox txtNascimento = new MaskedTextBox();
        private Button btnNovo = new Button();
        private Button btnSalvar = new Button();
        private Button btnExcluir = new Button();
        private Button btnDividas = new Button();

        private void InitializeComponent()
        {
            SuspendLayout();
            Text = "Vendinha — Clientes";
            ClientSize = new Size(900, 555);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;

            var lblBusca = new Label { Text = "Buscar por nome:", Location = new Point(15, 19), AutoSize = true };
            txtBusca.SetBounds(130, 15, 610, 25);
            btnBuscar.Text = "Buscar";
            btnBuscar.SetBounds(755, 13, 130, 29);
            btnBuscar.Click += btnBuscar_Click;

            dgvClientes.SetBounds(15, 55, 870, 260);
            dgvClientes.ReadOnly = true;
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.MultiSelect = false;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.AutoGenerateColumns = false;
            dgvClientes.RowHeadersVisible = false;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nome", DataPropertyName = "NomeCompleto", FillWeight = 180 });
            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "CPF", DataPropertyName = "Cpf" });
            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Idade", DataPropertyName = "Idade", FillWeight = 45 });
            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "E-mail", DataPropertyName = "Email", FillWeight = 140 });
            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Em aberto", DataPropertyName = "TotalDividas", DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
            dgvClientes.SelectionChanged += dgvClientes_SelectionChanged;

            btnAnterior.Text = "Anterior";
            btnAnterior.SetBounds(15, 325, 95, 30);
            btnAnterior.Enabled = false;
            btnAnterior.Click += btnAnterior_Click;
            btnProxima.Text = "Próxima";
            btnProxima.SetBounds(120, 325, 95, 30);
            btnProxima.Enabled = false;
            btnProxima.Click += btnProxima_Click;
            lblPagina.SetBounds(235, 332, 620, 25);

            lblCadastro.Text = "Novo cliente";
            lblCadastro.SetBounds(15, 375, 400, 25);
            var lblNome = new Label { Text = "Nome completo:", Location = new Point(15, 410), AutoSize = true };
            txtNome.SetBounds(125, 405, 350, 25);
            txtNome.MaxLength = 150;
            var lblCpf = new Label { Text = "CPF:", Location = new Point(500, 410), AutoSize = true };
            txtCpf.SetBounds(600, 405, 285, 25);
            txtCpf.MaxLength = 14;
            var lblEmail = new Label { Text = "E-mail (opcional):", Location = new Point(15, 450), AutoSize = true };
            txtEmail.SetBounds(125, 445, 350, 25);
            txtEmail.MaxLength = 254;
            var lblNascimento = new Label { Text = "Nascimento:", Location = new Point(500, 450), AutoSize = true };
            txtNascimento.Mask = "00/00/0000";
            txtNascimento.SetBounds(600, 445, 285, 25);

            btnNovo.Text = "Novo / Limpar";
            btnNovo.SetBounds(15, 495, 135, 35);
            btnNovo.Click += btnNovo_Click;
            btnSalvar.Text = "Salvar";
            btnSalvar.SetBounds(160, 495, 110, 35);
            btnSalvar.Click += btnSalvar_Click;
            btnExcluir.Text = "Excluir";
            btnExcluir.SetBounds(280, 495, 110, 35);
            btnExcluir.Enabled = false;
            btnExcluir.Click += btnExcluir_Click;
            btnDividas.Text = "Ver dívidas";
            btnDividas.SetBounds(750, 495, 135, 35);
            btnDividas.Enabled = false;
            btnDividas.Click += btnDividas_Click;

            Controls.AddRange(new Control[] { lblBusca, txtBusca, btnBuscar, dgvClientes, btnAnterior, btnProxima, lblPagina,
                lblCadastro, lblNome, txtNome, lblCpf, txtCpf, lblEmail, txtEmail, lblNascimento, txtNascimento,
                btnNovo, btnSalvar, btnExcluir, btnDividas });
            Load += ClientesForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
