namespace Cadastro_de_Extintores
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            label1 = new Label();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            dataGridView1 = new DataGridView();
            toolStrip2 = new ToolStrip();
            tsbNovo = new ToolStripButton();
            tsbAdicionar = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            tsbSalvar = new ToolStripButton();
            tsbExcluir = new ToolStripButton();
            label2 = new Label();
            txtCodigo = new TextBox();
            txtQuantidade = new TextBox();
            label3 = new Label();
            txtPreco = new TextBox();
            label4 = new Label();
            label5 = new Label();
            chkAtivo = new CheckBox();
            txtDescricao = new TextBox();
            label6 = new Label();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            toolStrip2.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 10F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 10F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 1, 0);
            tableLayoutPanel1.Controls.Add(dataGridView1, 1, 1);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 205);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(1406, 420);
            tableLayoutPanel1.TabIndex = 0;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 4;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 29F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 233F));
            tableLayoutPanel2.Controls.Add(label1, 1, 0);
            tableLayoutPanel2.Controls.Add(txtBuscar, 1, 1);
            tableLayoutPanel2.Controls.Add(btnBuscar, 2, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(13, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 40.3225822F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 59.6774178F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Size = new Size(1380, 62);
            tableLayoutPanel2.TabIndex = 1;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(32, 5);
            label1.Name = "label1";
            label1.Size = new Size(70, 20);
            label1.TabIndex = 0;
            label1.Text = "Pesquisar";
            // 
            // txtBuscar
            // 
            txtBuscar.Dock = DockStyle.Fill;
            txtBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBuscar.Location = new Point(32, 28);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(888, 27);
            txtBuscar.TabIndex = 1;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.Silver;
            btnBuscar.Dock = DockStyle.Fill;
            btnBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBuscar.Location = new Point(926, 28);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(217, 31);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(13, 71);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1380, 306);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // toolStrip2
            // 
            toolStrip2.AutoSize = false;
            toolStrip2.BackColor = Color.AliceBlue;
            toolStrip2.ImageScalingSize = new Size(24, 24);
            toolStrip2.Items.AddRange(new ToolStripItem[] { tsbNovo, tsbAdicionar, toolStripSeparator2, tsbSalvar, tsbExcluir });
            toolStrip2.Location = new Point(0, 0);
            toolStrip2.Name = "toolStrip2";
            toolStrip2.Size = new Size(1406, 31);
            toolStrip2.TabIndex = 3;
            toolStrip2.Text = "toolStrip2";
            // 
            // tsbNovo
            // 
            tsbNovo.Image = (Image)resources.GetObject("tsbNovo.Image");
            tsbNovo.ImageAlign = ContentAlignment.MiddleLeft;
            tsbNovo.ImageTransparentColor = Color.Magenta;
            tsbNovo.Name = "tsbNovo";
            tsbNovo.Size = new Size(73, 28);
            tsbNovo.Text = "&Novo";
            tsbNovo.Click += tsbNovo_Click;
            // 
            // tsbAdicionar
            // 
            tsbAdicionar.Image = (Image)resources.GetObject("tsbAdicionar.Image");
            tsbAdicionar.ImageAlign = ContentAlignment.MiddleLeft;
            tsbAdicionar.ImageTransparentColor = Color.Magenta;
            tsbAdicionar.Name = "tsbAdicionar";
            tsbAdicionar.Size = new Size(101, 28);
            tsbAdicionar.Text = "Adicionar";
            tsbAdicionar.ToolTipText = "Adicionar item";
            tsbAdicionar.Click += tsbAdicionar_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 31);
            // 
            // tsbSalvar
            // 
            tsbSalvar.Image = (Image)resources.GetObject("tsbSalvar.Image");
            tsbSalvar.ImageAlign = ContentAlignment.MiddleLeft;
            tsbSalvar.ImageTransparentColor = Color.Magenta;
            tsbSalvar.Name = "tsbSalvar";
            tsbSalvar.Size = new Size(77, 28);
            tsbSalvar.Text = "Salvar";
            tsbSalvar.ToolTipText = "Salvar";
            tsbSalvar.Click += tsbSalvar_Click;
            // 
            // tsbExcluir
            // 
            tsbExcluir.Image = (Image)resources.GetObject("tsbExcluir.Image");
            tsbExcluir.ImageAlign = ContentAlignment.MiddleLeft;
            tsbExcluir.ImageTransparentColor = Color.Magenta;
            tsbExcluir.Name = "tsbExcluir";
            tsbExcluir.Size = new Size(80, 28);
            tsbExcluir.Text = "Excluir";
            tsbExcluir.ToolTipText = "Excluir";
            tsbExcluir.Click += tsbExcluir_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(46, 51);
            label2.Name = "label2";
            label2.Size = new Size(61, 20);
            label2.TabIndex = 4;
            label2.Text = "Código:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(110, 48);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(125, 27);
            txtCodigo.TabIndex = 5;
            txtCodigo.TextChanged += txtCodigo_TextChanged;
            // 
            // txtQuantidade
            // 
            txtQuantidade.Location = new Point(358, 48);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.Size = new Size(125, 27);
            txtQuantidade.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(262, 51);
            label3.Name = "label3";
            label3.Size = new Size(90, 20);
            label3.TabIndex = 6;
            label3.Text = "Quantidade:";
            // 
            // txtPreco
            // 
            txtPreco.Location = new Point(572, 48);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(125, 27);
            txtPreco.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(517, 51);
            label4.Name = "label4";
            label4.Size = new Size(49, 20);
            label4.TabIndex = 8;
            label4.Text = "Preço:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(730, 51);
            label5.Name = "label5";
            label5.Size = new Size(47, 20);
            label5.TabIndex = 10;
            label5.Text = "Ativo:";
            // 
            // chkAtivo
            // 
            chkAtivo.AutoSize = true;
            chkAtivo.Location = new Point(783, 54);
            chkAtivo.Name = "chkAtivo";
            chkAtivo.Size = new Size(18, 17);
            chkAtivo.TabIndex = 11;
            chkAtivo.UseVisualStyleBackColor = true;
            // 
            // txtDescricao
            // 
            txtDescricao.Location = new Point(110, 105);
            txtDescricao.Multiline = true;
            txtDescricao.Name = "txtDescricao";
            txtDescricao.Size = new Size(691, 81);
            txtDescricao.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(30, 108);
            label6.Name = "label6";
            label6.Size = new Size(77, 20);
            label6.TabIndex = 12;
            label6.Text = "Descrição:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1406, 625);
            Controls.Add(txtDescricao);
            Controls.Add(label6);
            Controls.Add(chkAtivo);
            Controls.Add(label5);
            Controls.Add(txtPreco);
            Controls.Add(label4);
            Controls.Add(txtQuantidade);
            Controls.Add(label3);
            Controls.Add(txtCodigo);
            Controls.Add(label2);
            Controls.Add(toolStrip2);
            Controls.Add(tableLayoutPanel1);
            MinimumSize = new Size(850, 300);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastro de Produtos";
            Load += Form1_Load;
            Shown += Form1_Shown;
            ResizeEnd += Form1_ResizeEnd;
            Resize += Form1_Resize;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            toolStrip2.ResumeLayout(false);
            toolStrip2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private DataGridView dataGridView1;
        private TableLayoutPanel tableLayoutPanel2;
        private Label label1;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private ToolStrip toolStrip2;
        private ToolStripButton tsbNovo;
        private ToolStripButton tsbAdicionar;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton tsbExcluir;
        private Label label2;
        private TextBox txtCodigo;
        private TextBox txtQuantidade;
        private Label label3;
        private TextBox txtPreco;
        private Label label4;
        private Label label5;
        private CheckBox chkAtivo;
        private TextBox txtDescricao;
        private Label label6;
        private ToolStripButton tsbSalvar;
    }
}
