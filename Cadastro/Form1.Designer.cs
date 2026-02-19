namespace Cadastro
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
            PAGcadastro = new TabControl();
            tabPage1 = new TabPage();
            panel1 = new Panel();
            cbxTipodequadro = new ComboBox();
            cbxGenero = new ComboBox();
            data = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            LBLgenero = new Label();
            txtNome = new TextBox();
            label4 = new Label();
            btnCadastrar = new Button();
            LBLinformaçõesM = new Label();
            LBLdadosp = new Label();
            panel2 = new Panel();
            txtAlergias = new TextBox();
            LBLalergias = new Label();
            txtAltura = new MaskedTextBox();
            LBLaltura = new Label();
            Peso = new MaskedTextBox();
            LBLpeso = new Label();
            cbxTipoSanguineo = new ComboBox();
            LBLtiposanguíneo = new Label();
            v = new Panel();
            comboBox1 = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            LBLdatatriagem = new Label();
            LBLtipodequadro = new Label();
            LBLgênero = new Label();
            textBox1 = new TextBox();
            LBLnome = new Label();
            tabPage2 = new TabPage();
            btnatualizar = new Button();
            dataGridView1 = new DataGridView();
            PAGcadastro.SuspendLayout();
            tabPage1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            v.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // PAGcadastro
            // 
            PAGcadastro.Controls.Add(tabPage1);
            PAGcadastro.Controls.Add(tabPage2);
            PAGcadastro.Location = new Point(0, 0);
            PAGcadastro.Name = "PAGcadastro";
            PAGcadastro.SelectedIndex = 0;
            PAGcadastro.Size = new Size(788, 551);
            PAGcadastro.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(panel1);
            tabPage1.Controls.Add(btnCadastrar);
            tabPage1.Controls.Add(LBLinformaçõesM);
            tabPage1.Controls.Add(LBLdadosp);
            tabPage1.Controls.Add(panel2);
            tabPage1.Controls.Add(v);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(780, 523);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Cadastro";
            tabPage1.UseVisualStyleBackColor = true;
            tabPage1.Click += tabPage1_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(cbxTipodequadro);
            panel1.Controls.Add(cbxGenero);
            panel1.Controls.Add(data);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(LBLgenero);
            panel1.Controls.Add(txtNome);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(8, 34);
            panel1.Name = "panel1";
            panel1.Size = new Size(766, 171);
            panel1.TabIndex = 9;
            panel1.Paint += panel1_Paint;
            // 
            // cbxTipodequadro
            // 
            cbxTipodequadro.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxTipodequadro.FormattingEnabled = true;
            cbxTipodequadro.Location = new Point(261, 45);
            cbxTipodequadro.Name = "cbxTipodequadro";
            cbxTipodequadro.Size = new Size(121, 23);
            cbxTipodequadro.TabIndex = 9;
            cbxTipodequadro.SelectedIndexChanged += cbxTipodequadro_SelectedIndexChanged;
            // 
            // cbxGenero
            // 
            cbxGenero.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxGenero.FormattingEnabled = true;
            cbxGenero.Location = new Point(134, 45);
            cbxGenero.Name = "cbxGenero";
            cbxGenero.Size = new Size(121, 23);
            cbxGenero.TabIndex = 8;
            // 
            // data
            // 
            data.Location = new Point(130, 100);
            data.Name = "data";
            data.Size = new Size(234, 23);
            data.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(13, 100);
            label1.Name = "label1";
            label1.Size = new Size(111, 19);
            label1.TabIndex = 6;
            label1.Text = "Data da triagem:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(261, 27);
            label2.Name = "label2";
            label2.Size = new Size(88, 15);
            label2.TabIndex = 4;
            label2.Text = "Tipo de quadro";
            // 
            // LBLgenero
            // 
            LBLgenero.AutoSize = true;
            LBLgenero.Location = new Point(139, 27);
            LBLgenero.Name = "LBLgenero";
            LBLgenero.Size = new Size(45, 15);
            LBLgenero.TabIndex = 2;
            LBLgenero.Text = "Gênero";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(28, 45);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(100, 23);
            txtNome.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(28, 27);
            label4.Name = "label4";
            label4.Size = new Size(40, 15);
            label4.TabIndex = 0;
            label4.Text = "Nome";
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(306, 481);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(92, 36);
            btnCadastrar.TabIndex = 4;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click_1;
            // 
            // LBLinformaçõesM
            // 
            LBLinformaçõesM.AutoSize = true;
            LBLinformaçõesM.Font = new Font("Segoe UI", 15F);
            LBLinformaçõesM.Location = new Point(0, 236);
            LBLinformaçõesM.Name = "LBLinformaçõesM";
            LBLinformaçõesM.Size = new Size(196, 28);
            LBLinformaçõesM.TabIndex = 3;
            LBLinformaçõesM.Text = "Informações Médicas";
            LBLinformaçõesM.Click += label2_Click;
            // 
            // LBLdadosp
            // 
            LBLdadosp.AutoSize = true;
            LBLdadosp.Font = new Font("Segoe UI", 15F);
            LBLdadosp.Location = new Point(8, 3);
            LBLdadosp.Name = "LBLdadosp";
            LBLdadosp.Size = new Size(144, 28);
            LBLdadosp.TabIndex = 2;
            LBLdadosp.Text = "Dados Pessoais";
            LBLdadosp.Click += label1_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(txtAlergias);
            panel2.Controls.Add(LBLalergias);
            panel2.Controls.Add(txtAltura);
            panel2.Controls.Add(LBLaltura);
            panel2.Controls.Add(Peso);
            panel2.Controls.Add(LBLpeso);
            panel2.Controls.Add(cbxTipoSanguineo);
            panel2.Controls.Add(LBLtiposanguíneo);
            panel2.Location = new Point(8, 267);
            panel2.Name = "panel2";
            panel2.Size = new Size(766, 185);
            panel2.TabIndex = 1;
            // 
            // txtAlergias
            // 
            txtAlergias.Location = new Point(3, 98);
            txtAlergias.Multiline = true;
            txtAlergias.Name = "txtAlergias";
            txtAlergias.Size = new Size(223, 77);
            txtAlergias.TabIndex = 7;
            txtAlergias.TextChanged += txtAlergias_TextChanged;
            // 
            // LBLalergias
            // 
            LBLalergias.AutoSize = true;
            LBLalergias.Location = new Point(3, 80);
            LBLalergias.Name = "LBLalergias";
            LBLalergias.Size = new Size(49, 15);
            LBLalergias.TabIndex = 6;
            LBLalergias.Text = "Alergias";
            LBLalergias.Click += LBLalergias_Click;
            // 
            // txtAltura
            // 
            txtAltura.Location = new Point(396, 36);
            txtAltura.Mask = "0,00";
            txtAltura.Name = "txtAltura";
            txtAltura.Size = new Size(100, 23);
            txtAltura.TabIndex = 5;
            // 
            // LBLaltura
            // 
            LBLaltura.AutoSize = true;
            LBLaltura.Location = new Point(396, 18);
            LBLaltura.Name = "LBLaltura";
            LBLaltura.Size = new Size(39, 15);
            LBLaltura.TabIndex = 4;
            LBLaltura.Text = "Altura";
            LBLaltura.Click += LBLaltura_Click;
            // 
            // Peso
            // 
            Peso.Location = new Point(290, 36);
            Peso.Mask = "00,0";
            Peso.Name = "Peso";
            Peso.Size = new Size(100, 23);
            Peso.TabIndex = 3;
            Peso.MaskInputRejected += maskedTextBox1_MaskInputRejected;
            // 
            // LBLpeso
            // 
            LBLpeso.AutoSize = true;
            LBLpeso.Location = new Point(298, 18);
            LBLpeso.Name = "LBLpeso";
            LBLpeso.Size = new Size(32, 15);
            LBLpeso.TabIndex = 2;
            LBLpeso.Text = "Peso";
            // 
            // cbxTipoSanguineo
            // 
            cbxTipoSanguineo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxTipoSanguineo.FormattingEnabled = true;
            cbxTipoSanguineo.Location = new Point(22, 36);
            cbxTipoSanguineo.Name = "cbxTipoSanguineo";
            cbxTipoSanguineo.Size = new Size(121, 23);
            cbxTipoSanguineo.TabIndex = 1;
            // 
            // LBLtiposanguíneo
            // 
            LBLtiposanguíneo.AutoSize = true;
            LBLtiposanguíneo.Location = new Point(22, 18);
            LBLtiposanguíneo.Name = "LBLtiposanguíneo";
            LBLtiposanguíneo.Size = new Size(90, 15);
            LBLtiposanguíneo.TabIndex = 0;
            LBLtiposanguíneo.Text = "Tipo Sanguíneo";
            LBLtiposanguíneo.Click += LBLtiposanguíneo_Click;
            // 
            // v
            // 
            v.Controls.Add(comboBox1);
            v.Controls.Add(dateTimePicker1);
            v.Controls.Add(LBLdatatriagem);
            v.Controls.Add(LBLtipodequadro);
            v.Controls.Add(LBLgênero);
            v.Controls.Add(textBox1);
            v.Controls.Add(LBLnome);
            v.Location = new Point(8, 62);
            v.Name = "v";
            v.Size = new Size(766, 171);
            v.TabIndex = 0;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(134, 45);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 8;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(130, 100);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 7;
            // 
            // LBLdatatriagem
            // 
            LBLdatatriagem.AutoSize = true;
            LBLdatatriagem.Font = new Font("Segoe UI", 10F);
            LBLdatatriagem.Location = new Point(13, 100);
            LBLdatatriagem.Name = "LBLdatatriagem";
            LBLdatatriagem.Size = new Size(111, 19);
            LBLdatatriagem.TabIndex = 6;
            LBLdatatriagem.Text = "Data da triagem:";
            // 
            // LBLtipodequadro
            // 
            LBLtipodequadro.AutoSize = true;
            LBLtipodequadro.Location = new Point(261, 27);
            LBLtipodequadro.Name = "LBLtipodequadro";
            LBLtipodequadro.Size = new Size(88, 15);
            LBLtipodequadro.TabIndex = 4;
            LBLtipodequadro.Text = "Tipo de quadro";
            // 
            // LBLgênero
            // 
            LBLgênero.AutoSize = true;
            LBLgênero.Location = new Point(139, 27);
            LBLgênero.Name = "LBLgênero";
            LBLgênero.Size = new Size(45, 15);
            LBLgênero.TabIndex = 2;
            LBLgênero.Text = "Gênero";
            LBLgênero.Click += label1_Click_1;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(22, 45);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 1;
            // 
            // LBLnome
            // 
            LBLnome.AutoSize = true;
            LBLnome.Location = new Point(22, 27);
            LBLnome.Name = "LBLnome";
            LBLnome.Size = new Size(40, 15);
            LBLnome.TabIndex = 0;
            LBLnome.Text = "Nome";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(btnatualizar);
            tabPage2.Controls.Add(dataGridView1);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(780, 523);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Resultados";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnatualizar
            // 
            btnatualizar.Font = new Font("Segoe UI", 15F);
            btnatualizar.Location = new Point(312, 468);
            btnatualizar.Name = "btnatualizar";
            btnatualizar.Size = new Size(116, 49);
            btnatualizar.TabIndex = 1;
            btnatualizar.Text = "Atualizar";
            btnatualizar.UseVisualStyleBackColor = true;
            btnatualizar.Click += btnatualizar_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(8, 6);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(769, 456);
            dataGridView1.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 563);
            Controls.Add(PAGcadastro);
            Name = "Form1";
            Text = "Form1";
            PAGcadastro.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            v.ResumeLayout(false);
            v.PerformLayout();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl PAGcadastro;
        private TabPage tabPage1;
        private Panel panel2;
        private Panel v;
        private TabPage tabPage2;
        private Label LBLinformaçõesM;
        private Label LBLdadosp;
        private Label LBLnome;
        private Label LBLgênero;
        private TextBox textBox1;
        private Label LBLtipodequadro;
        private DateTimePicker dateTimePicker1;
        private Label LBLdatatriagem;
        private Label LBLtiposanguíneo;
        private Panel panel1;
        private ComboBox cbxTipodequadro;
        private ComboBox cbxGenero;
        private DateTimePicker data;
        private Label label1;
        private Label label2;
        private Label LBLgenero;
        private TextBox txtNome;
        private Label label4;
        private ComboBox comboBox1;
        private ComboBox cbxTipoSanguineo;
        private MaskedTextBox Peso;
        private Label LBLpeso;
        private MaskedTextBox txtAltura;
        private Label LBLaltura;
        private TextBox txtAlergias;
        private Label LBLalergias;
        private Button btnatualizar;
        private DataGridView dataGridView1;
        private Button btnCadastrar;
    }
}
