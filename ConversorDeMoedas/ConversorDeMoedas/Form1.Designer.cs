namespace ConversorDeMoedas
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
            groupBox1 = new GroupBox();
            btnConverter = new Button();
            cmbDestino = new ComboBox();
            lblSeta = new Label();
            cmbOrigem = new ComboBox();
            lblMoedas = new Label();
            txtBoxValor = new TextBox();
            lblDigite = new Label();
            lblTituloResultado = new Label();
            lblResultado = new Label();
            lblInfoTaxa = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnConverter);
            groupBox1.Controls.Add(cmbDestino);
            groupBox1.Controls.Add(lblSeta);
            groupBox1.Controls.Add(cmbOrigem);
            groupBox1.Controls.Add(lblMoedas);
            groupBox1.Controls.Add(txtBoxValor);
            groupBox1.Controls.Add(lblDigite);
            groupBox1.Location = new Point(15, 15);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(600, 300);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Informações da Conversão";
            // 
            // btnConverter
            // 
            btnConverter.BackColor = SystemColors.Control;
            btnConverter.Cursor = Cursors.Hand;
            btnConverter.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnConverter.ForeColor = Color.RoyalBlue;
            btnConverter.Location = new Point(30, 220);
            btnConverter.Name = "btnConverter";
            btnConverter.Size = new Size(540, 50);
            btnConverter.TabIndex = 6;
            btnConverter.Text = "CONVERTER";
            btnConverter.UseVisualStyleBackColor = false;
            btnConverter.Click += btnConverter_Click;
            // 
            // cmbDestino
            // 
            cmbDestino.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDestino.Font = new Font("Segoe UI", 11F);
            cmbDestino.FormattingEnabled = true;
            cmbDestino.Location = new Point(330, 155);
            cmbDestino.Name = "cmbDestino";
            cmbDestino.Size = new Size(240, 28);
            cmbDestino.TabIndex = 5;
            // 
            // lblSeta
            // 
            lblSeta.AutoSize = true;
            lblSeta.Font = new Font("Segoe UI", 20F);
            lblSeta.Location = new Point(283, 146);
            lblSeta.Name = "lblSeta";
            lblSeta.Size = new Size(41, 37);
            lblSeta.TabIndex = 4;
            lblSeta.Text = "⇄";
            // 
            // cmbOrigem
            // 
            cmbOrigem.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOrigem.Font = new Font("Segoe UI", 11F);
            cmbOrigem.FormattingEnabled = true;
            cmbOrigem.Location = new Point(30, 155);
            cmbOrigem.Name = "cmbOrigem";
            cmbOrigem.RightToLeft = RightToLeft.No;
            cmbOrigem.Size = new Size(240, 28);
            cmbOrigem.TabIndex = 3;
            // 
            // lblMoedas
            // 
            lblMoedas.AutoSize = true;
            lblMoedas.Location = new Point(30, 130);
            lblMoedas.Name = "lblMoedas";
            lblMoedas.Size = new Size(49, 15);
            lblMoedas.TabIndex = 2;
            lblMoedas.Text = "Moedas";
            // 
            // txtBoxValor
            // 
            txtBoxValor.Font = new Font("Segoe UI", 12F);
            txtBoxValor.Location = new Point(30, 75);
            txtBoxValor.Name = "txtBoxValor";
            txtBoxValor.Size = new Size(540, 29);
            txtBoxValor.TabIndex = 1;
            // 
            // lblDigite
            // 
            lblDigite.AutoSize = true;
            lblDigite.Location = new Point(30, 50);
            lblDigite.Name = "lblDigite";
            lblDigite.Size = new Size(80, 15);
            lblDigite.TabIndex = 0;
            lblDigite.Text = "Insira o valor: ";
            lblDigite.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblTituloResultado
            // 
            lblTituloResultado.AutoSize = true;
            lblTituloResultado.Location = new Point(15, 330);
            lblTituloResultado.Name = "lblTituloResultado";
            lblTituloResultado.Size = new Size(111, 15);
            lblTituloResultado.TabIndex = 1;
            lblTituloResultado.Text = "Resultado Estimado";
            // 
            // lblResultado
            // 
            lblResultado.BackColor = SystemColors.Control;
            lblResultado.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblResultado.ForeColor = Color.DarkGreen;
            lblResultado.Location = new Point(15, 360);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(600, 45);
            lblResultado.TabIndex = 2;
            lblResultado.Text = "R$ 0.00 BRL";
            lblResultado.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblInfoTaxa
            // 
            lblInfoTaxa.Location = new Point(15, 410);
            lblInfoTaxa.Name = "lblInfoTaxa";
            lblInfoTaxa.Size = new Size(600, 40);
            lblInfoTaxa.TabIndex = 3;
            lblInfoTaxa.Text = "Aguardando conversão...";
            lblInfoTaxa.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(634, 461);
            Controls.Add(lblInfoTaxa);
            Controls.Add(lblResultado);
            Controls.Add(lblTituloResultado);
            Controls.Add(groupBox1);
            Cursor = Cursors.Hand;
            ForeColor = SystemColors.ActiveCaptionText;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Conversor de Moedas (USD / BRL)";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtBoxValor;
        private Label lblDigite;
        private Label lblSeta;
        private ComboBox cmbOrigem;
        private Label lblMoedas;
        private Button btnConverter;
        private ComboBox cmbDestino;
        private Label lblTituloResultado;
        private Label lblResultado;
        private Label lblInfoTaxa;
    }
}
