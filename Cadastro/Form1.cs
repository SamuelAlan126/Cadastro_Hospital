using Cadastro_de_Pacientes;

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
            cbxTipodequadro.Items.Add("Leve");
            cbxTipodequadro.Items.Add("Moderado");
            cbxTipodequadro.Items.Add("Grave");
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

        private void cbxTipodequadro_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtAlergias_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCadastrar_Click_1(object sender, EventArgs e)
        {
            Paciente paciente = new Paciente();
            paciente.Nome = txtNome.Text;
            paciente.Genero = cbxGenero.SelectedItem.ToString();
            paciente.DataNascimento = data.Value.Date;
            paciente.Idade = DateTime.Now.Year - paciente.DataNascimento.Year;
            paciente.InformacoesMedicas.Altura = Convert.ToDouble(txtAltura.Text);
            paciente.InformacoesMedicas.Peso = Convert.ToDouble(Peso.Text);
            paciente.InformacoesMedicas.TipoSanguineo = cbxTipoSanguineo.SelectedItem.ToString();
            paciente.InformacoesMedicas.Alergia = txtAlergias.Text;

            BancoDeDados.InserirPaciente(paciente);

            MessageBox.Show("Paciente Cadastrado!");

            txtAlergias.Text = txtAltura.Text = cbxTipodequadro.Text = txtNome.Text
                = Peso.Text = string.Empty;
            cbxGenero.SelectedIndex = cbxTipoSanguineo.SelectedIndex = -1;
            data.Value = DateTime.Now;
        }

        private void btnatualizar_Click(object sender, EventArgs e)
        {

        }
    }
}
