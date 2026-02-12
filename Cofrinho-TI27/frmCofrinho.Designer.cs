namespace Cofrinho_TI27
{
    partial class frmCofrinho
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
            txtCofrinho = new TextBox();
            btnSacar = new Button();
            btnDepositar = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            txtValorSaque = new TextBox();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            txtValorDepositar = new TextBox();
            groupBox3 = new GroupBox();
            lblSaldo = new Label();
            btnSaldo = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // txtCofrinho
            // 
            txtCofrinho.BackColor = Color.White;
            txtCofrinho.Enabled = false;
            txtCofrinho.Font = new Font("Segoe UI Black", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtCofrinho.ForeColor = Color.Black;
            txtCofrinho.Location = new Point(272, 23);
            txtCofrinho.Name = "txtCofrinho";
            txtCofrinho.PlaceholderText = "Cofrinho Digital";
            txtCofrinho.ReadOnly = true;
            txtCofrinho.Size = new Size(236, 44);
            txtCofrinho.TabIndex = 0;
            txtCofrinho.Text = "Cofrinho Digital";
            txtCofrinho.TextAlign = HorizontalAlignment.Center;
            // 
            // btnSacar
            // 
            btnSacar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSacar.Location = new Point(37, 148);
            btnSacar.Name = "btnSacar";
            btnSacar.Size = new Size(94, 36);
            btnSacar.TabIndex = 1;
            btnSacar.Text = "Sacar";
            btnSacar.UseVisualStyleBackColor = true;
            btnSacar.Click += btnSacar_Click;
            // 
            // btnDepositar
            // 
            btnDepositar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDepositar.Location = new Point(28, 148);
            btnDepositar.Name = "btnDepositar";
            btnDepositar.Size = new Size(123, 36);
            btnDepositar.TabIndex = 1;
            btnDepositar.Text = "Depositar";
            btnDepositar.UseVisualStyleBackColor = true;
            btnDepositar.Click += btnDepositar_Click;
            // 
            // txtValorSaque
            // 
            txtValorSaque.Location = new Point(16, 94);
            txtValorSaque.Name = "txtValorSaque";
            txtValorSaque.PlaceholderText = "Digite um valor:";
            txtValorSaque.Size = new Size(136, 27);
            txtValorSaque.TabIndex = 3;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(txtValorSaque);
            groupBox1.Controls.Add(btnSacar);
            groupBox1.Location = new Point(124, 89);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(170, 263);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Saque";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.Transparent;
            groupBox2.Controls.Add(txtValorDepositar);
            groupBox2.Controls.Add(btnDepositar);
            groupBox2.Location = new Point(311, 89);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(170, 263);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Deposito";
            // 
            // txtValorDepositar
            // 
            txtValorDepositar.Location = new Point(15, 94);
            txtValorDepositar.Name = "txtValorDepositar";
            txtValorDepositar.PlaceholderText = "Digite um valor:";
            txtValorDepositar.Size = new Size(136, 27);
            txtValorDepositar.TabIndex = 3;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.Transparent;
            groupBox3.Controls.Add(lblSaldo);
            groupBox3.Controls.Add(btnSaldo);
            groupBox3.Location = new Point(498, 89);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(170, 263);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            groupBox3.Text = "Saldo";
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSaldo.Location = new Point(28, 94);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(114, 31);
            lblSaldo.TabIndex = 2;
            lblSaldo.Text = "R$: ••••••";
            // 
            // btnSaldo
            // 
            btnSaldo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaldo.Location = new Point(28, 148);
            btnSaldo.Name = "btnSaldo";
            btnSaldo.Size = new Size(123, 36);
            btnSaldo.TabIndex = 1;
            btnSaldo.Text = "Ver Saldo";
            btnSaldo.UseVisualStyleBackColor = true;
            btnSaldo.Click += btnSaldo_Click;
            // 
            // frmCofrinho
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(750, 501);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(txtCofrinho);
            Name = "frmCofrinho";
            Text = "Cofrinho Digital";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCofrinho;
        private Button btnSacar;
        private Button btnDepositar;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private TextBox txtValorSaque;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private TextBox txtValorDepositar;
        private GroupBox groupBox3;
        private Label lblSaldo;
        private Button btnSaldo;
    }
}
