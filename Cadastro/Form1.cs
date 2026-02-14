using MySql.Data.MySqlClient;

namespace Cadastro
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cbxGenero.Items.Add("M");
            cbxGenero.Items.Add("F");

            cbxTipoSanguineo.Items.Add("A-");
            cbxTipoSanguineo.Items.Add("A+");
            cbxTipoSanguineo.Items.Add("B-");
            cbxTipoSanguineo.Items.Add("B+");
            cbxTipoSanguineo.Items.Add("AB-");
            cbxTipoSanguineo.Items.Add("AB+");
            cbxTipoSanguineo.Items.Add("O+");
            cbxTipoSanguineo.Items.Add("O-");
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            Paciente atleta = new Atleta();
            atleta.Nome = txtNome.Text;
            atleta.Nacionalidade = cbxTipodequadro.Text;
            atleta.Modalidade = txtModalidade.Text;
            atleta.Genero = cbxGenero.SelectedItem.ToString();
            atleta.DataNascimento = data.Value.Date;
            atleta.Idade = DateTime.Now.Year - atleta.DataNascimento.Year;
            atleta.InformacoesMedicas.Altura = Convert.ToDouble(txtAltura.Text);
            atleta.InformacoesMedicas.Peso = Convert.ToDouble(Peso.Text);
            atleta.InformacoesMedicas.TipoSanguineo = cbxTipoSanguineo.SelectedItem.ToString();
            atleta.InformacoesMedicas.Alergia = txtAlergias.Text;
           

            BancoDeDados.InserirAtleta(atleta);

            MessageBox.Show("Atleta Cadastrado!");

            txtAlergias.Text = txtAltura.Text = cbxTipodequadro.Text = txtNome.Text
                = Peso.Text = string.Empty;
            cbxGenero.SelectedIndex = cbxTipoSanguineo.SelectedIndex = -1;
            data.Value = DateTime.Now;
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void LBLaltura_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LBLalergias_Click(object sender, EventArgs e)
        {

        }

        private void LBLtiposanguíneo_Click(object sender, EventArgs e)
        {

        }
    }
}
