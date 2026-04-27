using System.Collections;
using System.Security.Cryptography;
using static System.Windows.Forms.DataFormats;

namespace Cadastro_de_Extintores
{
    public partial class Form1 : Form
    {
        private int _tamanhoInicialForm = 1;
        private bool _formCarregado = false;

        private List<Produto> lista = new List<Produto>();
        private int _id = 1;
        private int linhaSelecionada = -1;


        public Form1()
        {
            InitializeComponent();
        }

        private void CriarColunasNaGradeProdutos()
        {
            dataGridView1.Columns.Add("id", "ID");
            dataGridView1.Columns.Add("Codigo", "Código");
            dataGridView1.Columns.Add("Descricao", "Descrição do produto");
            dataGridView1.Columns.Add("Quantidade", "Qtde");
            dataGridView1.Columns.Add("Preco", "Preço");
            dataGridView1.Columns.Add("Ativo", "Ativo");
        }

        private void ConfigurarGradeProdutos()
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new Font("Arial", 9);

            dataGridView1.Columns["id"].Visible = false;

            dataGridView1.Columns["Codigo"].HeaderText = "Código";
            dataGridView1.Columns["Codigo"].Width = 80;
            dataGridView1.Columns["Codigo"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns["Codigo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dataGridView1.Columns["Descricao"].HeaderText = "Descrição do produto";
            dataGridView1.Columns["Descricao"].Width = 280;

            dataGridView1.Columns["Quantidade"].HeaderText = "Qtde";
            dataGridView1.Columns["Quantidade"].Width = 60;
            dataGridView1.Columns["Quantidade"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns["Quantidade"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns["Quantidade"].DefaultCellStyle.Format = "N0";

            dataGridView1.Columns["Preco"].HeaderText = "Preço";
            dataGridView1.Columns["Preco"].Width = 60;
            dataGridView1.Columns["Preco"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns["Preco"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns["Preco"].DefaultCellStyle.Format = "N2";

            dataGridView1.Columns["Ativo"].HeaderText = "Ativo";
            dataGridView1.Columns["Ativo"].Width = 50;
            dataGridView1.Columns["Ativo"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns["Ativo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            for (int i = 0; i < dataGridView1.Columns.Count; i++)
            {
                if (dataGridView1.Columns[i].Visible == true)
                    dataGridView1.Columns[i].Tag = dataGridView1.Columns[i].Width;
            }


            Formatacao.RedimensionarGrade(dataGridView1, Width, _tamanhoInicialForm, "Descricao");
        }




        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                linhaSelecionada = e.RowIndex;

                var linha = dataGridView1.Rows[e.RowIndex];

                txtCodigo.Text = linha.Cells["Codigo"].Value?.ToString();
                txtDescricao.Text = linha.Cells["Descricao"].Value?.ToString();
                txtQuantidade.Text = linha.Cells["Quantidade"].Value?.ToString();
                txtPreco.Text = linha.Cells["Preco"].Value?.ToString();

                chkAtivo.Checked = linha.Cells["Ativo"].Value?.ToString() == "S";
            }
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            _tamanhoInicialForm = Width;
            _formCarregado = true;

            CriarColunasNaGradeProdutos();
            ConfigurarGradeProdutos();

            dataGridView1.AllowUserToAddRows = false;
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            if (_formCarregado)
            {
                if (WindowState == FormWindowState.Maximized || WindowState == FormWindowState.Normal)
                {
                    Formatacao.RedimensionarGrade(dataGridView1, Width, _tamanhoInicialForm, "Descricao");

                }
            }
        }

        private void Form1_ResizeEnd(object sender, EventArgs e)
        {
            if (_formCarregado)
                Formatacao.RedimensionarGrade(dataGridView1, Width, _tamanhoInicialForm, "Descricao");
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string texto = txtBuscar.Text.ToLower();

            dataGridView1.Rows.Clear();

            foreach (var p in lista)
            {
                if (p.Descricao.ToLower().Contains(texto))
                {
                    dataGridView1.Rows.Add(
                        p.Id,
                        p.Codigo,
                        p.Descricao,
                        p.Quantidade,
                        p.Preco,
                        p.Ativo
                    );
                }
            }
        }

        private void tsbAdicionar_Click(object sender, EventArgs e)
        {
            Produto p = new Produto();

            p.Id = _id++;
            p.Codigo = txtCodigo.Text;
            p.Descricao = txtDescricao.Text;

            int quantidade;
            int.TryParse(txtQuantidade.Text, out quantidade);
            p.Quantidade = quantidade;

            decimal preco;
            decimal.TryParse(txtPreco.Text, out preco);
            p.Preco = preco;

            p.Ativo = chkAtivo.Checked ? 'S' : 'N';

            lista.Add(p);

            AdicionarNaGrid(p);

            LimparCampos();
        }

        private void tsbSalvar_Click(object sender, EventArgs e)
        {
            if (linhaSelecionada >= 0)
            {
                var linha = dataGridView1.Rows[linhaSelecionada];

                linha.Cells["Codigo"].Value = txtCodigo.Text;
                linha.Cells["Descricao"].Value = txtDescricao.Text;
                linha.Cells["Quantidade"].Value = txtQuantidade.Text;
                linha.Cells["Preco"].Value = txtPreco.Text;
                linha.Cells["Ativo"].Value = chkAtivo.Checked ? "S" : "N";

                MessageBox.Show("Produto atualizado!");
            }
            else
            {
                tsbAdicionar_Click(sender, e);
            }

            LimparCampos();
            linhaSelecionada = -1;
            MessageBox.Show("Dados salvos!");
        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void toolStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtDescricao_TextChanged(object sender, EventArgs e)
        {

        }

        private void AdicionarNaGrid(Produto p)
        {
            dataGridView1.Rows.Add(
                p.Id,
                p.Codigo,
                p.Descricao,
                p.Quantidade,
                p.Preco,
                p.Ativo
            );
        }

        private void LimparCampos()
        {
            txtCodigo.Clear();
            txtDescricao.Clear();
            txtQuantidade.Clear();
            txtPreco.Clear();
            chkAtivo.Checked = false;

            txtCodigo.Focus();
        }


        private void tsbExcluir_Click(object sender, EventArgs e)
        {
            if (linhaSelecionada >= 0)
            {
                dataGridView1.Rows.RemoveAt(linhaSelecionada);
                lista.RemoveAt(linhaSelecionada);

                MessageBox.Show("Produto excluído!");

                LimparCampos();
                linhaSelecionada = -1;
            }
            else
            {
                MessageBox.Show("Selecione um produto!");
            }
        }

        private void tsbEditar_Click(object sender, EventArgs e)
        {

        }

        private void tsbNovo_Click(object sender, EventArgs e)
        {

            txtCodigo.Clear();
            txtDescricao.Clear();
            txtQuantidade.Clear();
            txtPreco.Clear();
            chkAtivo.Checked = false;

            txtCodigo.Focus();
        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {

        }
    }
}


