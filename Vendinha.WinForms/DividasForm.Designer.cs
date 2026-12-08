namespace Vendinha.WinForms
{
    partial class DividasForm
    {
        private Label lblCliente = new Label();
        private DataGridView dgvDividas = new DataGridView();
        private NumericUpDown nudValor = new NumericUpDown();
        private Button btnAdicionar = new Button();
        private Button btnPagar = new Button();
        private Button btnAtualizar = new Button();
        private Button btnFechar = new Button();

        private void InitializeComponent()
        {
            SuspendLayout();
            Text = "Vendinha — Dívidas";
            ClientSize = new Size(720, 405);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            lblCliente.SetBounds(15, 15, 690, 30);
            lblCliente.AutoEllipsis = true;

            dgvDividas.SetBounds(15, 50, 690, 240);
            dgvDividas.ReadOnly = true;
            dgvDividas.AllowUserToAddRows = false;
            dgvDividas.AllowUserToDeleteRows = false;
            dgvDividas.MultiSelect = false;
            dgvDividas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDividas.AutoGenerateColumns = false;
            dgvDividas.RowHeadersVisible = false;
            dgvDividas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDividas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Valor", DataPropertyName = "Valor", DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
            dgvDividas.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "Paga", DataPropertyName = "Paga", FillWeight = 45 });
            dgvDividas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Criada em", DataPropertyName = "DataCriacao", FillWeight = 140, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" } });
            dgvDividas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Paga em", DataPropertyName = "DataPagamento", FillWeight = 140, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm", NullValue = "—" } });
            dgvDividas.SelectionChanged += dgvDividas_SelectionChanged;

            var lblValor = new Label { Text = "Valor (R$):", Location = new Point(15, 315), AutoSize = true };
            nudValor.SetBounds(90, 310, 140, 25);
            nudValor.DecimalPlaces = 2;
            nudValor.Minimum = 0.01m;
            nudValor.Maximum = 999999999.99m;
            nudValor.Value = 0.01m;
            nudValor.ThousandsSeparator = true;
            btnAdicionar.Text = "Adicionar dívida";
            btnAdicionar.SetBounds(245, 307, 140, 32);
            btnAdicionar.Click += btnAdicionar_Click;
            btnPagar.Text = "Registrar pagamento";
            btnPagar.SetBounds(505, 307, 200, 32);
            btnPagar.Enabled = false;
            btnPagar.Click += btnPagar_Click;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.SetBounds(15, 355, 110, 32);
            btnAtualizar.Click += btnAtualizar_Click;
            btnFechar.Text = "Fechar";
            btnFechar.SetBounds(595, 355, 110, 32);
            btnFechar.Click += btnFechar_Click;
            Controls.AddRange(new Control[] { lblCliente, dgvDividas, lblValor, nudValor, btnAdicionar, btnPagar, btnAtualizar, btnFechar });
            Load += DividasForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
