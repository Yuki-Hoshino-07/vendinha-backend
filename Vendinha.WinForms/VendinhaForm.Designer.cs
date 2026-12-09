namespace Vendinha.WinForms
{
    public partial class VendinhaForm
    {
        private TextBox txtBusca = new TextBox();
        private TextBox txtNome = new TextBox();
        private TextBox txtCpf = new TextBox();
        private TextBox txtEmail = new TextBox();
        private DateTimePicker nascimento = new DateTimePicker();
        private DataGridView clientes = new DataGridView();
        private DataGridView dividas = new DataGridView();
        private NumericUpDown valor = new NumericUpDown();
        private Label pagina = new Label();
        private Label cadastro = new Label();
        private Label clienteDividas = new Label();
        private Label saldo = new Label();
        private Button anterior = new Button();
        private Button proxima = new Button();
        private Button salvar = new Button();
        private Button excluir = new Button();
        private Button adicionar = new Button();
        private Button pagar = new Button();

        private void InitializeComponent()
        {
            Text = "Vendinha";
            ClientSize = new Size(1100, 550);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleDimensions = new SizeF(7, 15);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(new Label { Text = "Buscar por nome:", Location = new Point(15, 19), AutoSize = true });
            txtBusca.SetBounds(135, 15, 405, 25);
            var buscar = new Button { Text = "Buscar", Location = new Point(550, 13), Size = new Size(115, 30) };
            buscar.Click += Buscar_Click;

            clientes.SetBounds(15, 55, 650, 230);
            dividas.SetBounds(690, 55, 395, 300);
            ConfigurarTabela(clientes);
            ConfigurarTabela(dividas);
            clientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", Visible = false });
            dividas.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", Visible = false });
            clientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nome", FillWeight = 160 });
            clientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "CPF", FillWeight = 110 });
            clientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Idade", FillWeight = 45 });
            clientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Em aberto", DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
            dividas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Valor", DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
            dividas.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "Paga", FillWeight = 50 });
            dividas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Criada em", FillWeight = 140, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" } });
            dividas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Paga em", FillWeight = 140, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm", NullValue = "—" } });
            foreach (DataGridViewColumn coluna in clientes.Columns)
                coluna.SortMode = DataGridViewColumnSortMode.NotSortable;
            foreach (DataGridViewColumn coluna in dividas.Columns)
                coluna.SortMode = DataGridViewColumnSortMode.NotSortable;
            clientes.SelectionChanged += ClienteSelecionado;
            dividas.SelectionChanged += DividaSelecionada;

            anterior.Text = "Anterior";
            anterior.SetBounds(15, 295, 90, 30);
            proxima.Text = "Próxima";
            proxima.SetBounds(115, 295, 90, 30);
            anterior.Click += Pagina_Click;
            proxima.Click += Pagina_Click;
            pagina.SetBounds(220, 302, 445, 25);
            cadastro.SetBounds(15, 345, 650, 25);
            Controls.Add(new Label { Text = "Nome completo:", Location = new Point(15, 385), AutoSize = true });
            txtNome.SetBounds(125, 380, 540, 25);
            txtNome.MaxLength = 150;
            Controls.Add(new Label { Text = "CPF:", Location = new Point(15, 425), AutoSize = true });
            txtCpf.SetBounds(125, 420, 220, 25);
            txtCpf.MaxLength = 14;
            Controls.Add(new Label { Text = "Nascimento:", Location = new Point(365, 425), AutoSize = true });
            nascimento.SetBounds(455, 420, 210, 25);
            nascimento.Format = DateTimePickerFormat.Short;
            nascimento.ShowCheckBox = true;
            Controls.Add(new Label { Text = "E-mail (opcional):", Location = new Point(15, 465), AutoSize = true });
            txtEmail.SetBounds(125, 460, 540, 25);
            txtEmail.MaxLength = 254;
            var novo = new Button { Text = "Novo / Limpar", Location = new Point(15, 500), Size = new Size(125, 32) };
            novo.Click += Novo_Click;
            salvar.Text = "Salvar";
            salvar.SetBounds(150, 500, 110, 32);
            salvar.Click += Salvar_Click;
            excluir.Text = "Excluir";
            excluir.SetBounds(270, 500, 110, 32);
            excluir.Click += Excluir_Click;

            clienteDividas.SetBounds(690, 18, 395, 30);
            clienteDividas.AutoEllipsis = true;
            saldo.SetBounds(690, 365, 395, 30);
            Controls.Add(new Label { Text = "Valor (R$):", Location = new Point(690, 425), AutoSize = true });
            valor.SetBounds(775, 420, 180, 25);
            valor.DecimalPlaces = 2;
            valor.Minimum = 0.01m;
            valor.Maximum = 999999999.99m;
            valor.Value = 0.01m;
            valor.ThousandsSeparator = true;
            adicionar.Text = "Adicionar dívida";
            adicionar.SetBounds(690, 460, 165, 32);
            adicionar.Click += Adicionar_Click;
            pagar.Text = "Registrar pagamento";
            pagar.SetBounds(865, 460, 220, 32);
            pagar.Click += Pagar_Click;
            Controls.AddRange(new Control[] { txtBusca, buscar, clientes, dividas, anterior, proxima, pagina,
                cadastro, txtNome, txtCpf, nascimento, txtEmail, novo, salvar, excluir, clienteDividas, saldo,
                valor, adicionar, pagar });
        }

        private static void ConfigurarTabela(DataGridView tabela)
        {
            tabela.ReadOnly = true;
            tabela.AllowUserToAddRows = false;
            tabela.AllowUserToDeleteRows = false;
            tabela.MultiSelect = false;
            tabela.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabela.AutoGenerateColumns = false;
            tabela.RowHeadersVisible = false;
            tabela.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

    }
}
