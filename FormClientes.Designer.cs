namespace Box_house
{
    partial class FormClientes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gbSeleçaoCadastroCliente = new System.Windows.Forms.GroupBox();
            this.btnBuscarNome = new System.Windows.Forms.Button();
            this.btnLimparCampos = new System.Windows.Forms.Button();
            this.btnSalvarCliente = new System.Windows.Forms.Button();
            this.mtbTelefoneCliente = new System.Windows.Forms.MaskedTextBox();
            this.tbNomedoPet = new System.Windows.Forms.TextBox();
            this.tbNomedoCliente = new System.Windows.Forms.TextBox();
            this.lbNomedoPet = new System.Windows.Forms.Label();
            this.lbTelefoneCliente = new System.Windows.Forms.Label();
            this.lbNomedoCliente = new System.Windows.Forms.Label();
            this.gbSeleçãoListaCliente = new System.Windows.Forms.GroupBox();
            this.dgvTelaClienteCadastrado = new System.Windows.Forms.DataGridView();
            this.gbSeleçaoCadastroCliente.SuspendLayout();
            this.gbSeleçãoListaCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTelaClienteCadastrado)).BeginInit();
            this.SuspendLayout();
            // 
            // gbSeleçaoCadastroCliente
            // 
            this.gbSeleçaoCadastroCliente.Controls.Add(this.btnBuscarNome);
            this.gbSeleçaoCadastroCliente.Controls.Add(this.btnLimparCampos);
            this.gbSeleçaoCadastroCliente.Controls.Add(this.btnSalvarCliente);
            this.gbSeleçaoCadastroCliente.Controls.Add(this.mtbTelefoneCliente);
            this.gbSeleçaoCadastroCliente.Controls.Add(this.tbNomedoPet);
            this.gbSeleçaoCadastroCliente.Controls.Add(this.tbNomedoCliente);
            this.gbSeleçaoCadastroCliente.Controls.Add(this.lbNomedoPet);
            this.gbSeleçaoCadastroCliente.Controls.Add(this.lbTelefoneCliente);
            this.gbSeleçaoCadastroCliente.Controls.Add(this.lbNomedoCliente);
            this.gbSeleçaoCadastroCliente.Location = new System.Drawing.Point(12, 12);
            this.gbSeleçaoCadastroCliente.Name = "gbSeleçaoCadastroCliente";
            this.gbSeleçaoCadastroCliente.Size = new System.Drawing.Size(776, 184);
            this.gbSeleçaoCadastroCliente.TabIndex = 0;
            this.gbSeleçaoCadastroCliente.TabStop = false;
            this.gbSeleçaoCadastroCliente.Text = "Cadastro de Novo Cliente";
            // 
            // btnBuscarNome
            // 
            this.btnBuscarNome.Location = new System.Drawing.Point(421, 149);
            this.btnBuscarNome.Name = "btnBuscarNome";
            this.btnBuscarNome.Size = new System.Drawing.Size(195, 29);
            this.btnBuscarNome.TabIndex = 8;
            this.btnBuscarNome.Text = "Buscar por Nome";
            this.btnBuscarNome.UseVisualStyleBackColor = true;
            this.btnBuscarNome.Click += new System.EventHandler(this.btnBuscarNome_Click);
            // 
            // btnLimparCampos
            // 
            this.btnLimparCampos.Location = new System.Drawing.Point(210, 149);
            this.btnLimparCampos.Name = "btnLimparCampos";
            this.btnLimparCampos.Size = new System.Drawing.Size(205, 29);
            this.btnLimparCampos.TabIndex = 7;
            this.btnLimparCampos.Text = "Limpar Campos";
            this.btnLimparCampos.UseVisualStyleBackColor = true;
            this.btnLimparCampos.Click += new System.EventHandler(this.btnLimparCampos_Click);
            // 
            // btnSalvarCliente
            // 
            this.btnSalvarCliente.Location = new System.Drawing.Point(9, 149);
            this.btnSalvarCliente.Name = "btnSalvarCliente";
            this.btnSalvarCliente.Size = new System.Drawing.Size(195, 29);
            this.btnSalvarCliente.TabIndex = 6;
            this.btnSalvarCliente.Text = "Salvar Cliente";
            this.btnSalvarCliente.UseVisualStyleBackColor = true;
            this.btnSalvarCliente.Click += new System.EventHandler(this.btnSalvarCliente_Click);
            // 
            // mtbTelefoneCliente
            // 
            this.mtbTelefoneCliente.Location = new System.Drawing.Point(112, 47);
            this.mtbTelefoneCliente.Mask = "(99) 00000-0000";
            this.mtbTelefoneCliente.Name = "mtbTelefoneCliente";
            this.mtbTelefoneCliente.Size = new System.Drawing.Size(100, 20);
            this.mtbTelefoneCliente.TabIndex = 5;
            // 
            // tbNomedoPet
            // 
            this.tbNomedoPet.Location = new System.Drawing.Point(112, 79);
            this.tbNomedoPet.Name = "tbNomedoPet";
            this.tbNomedoPet.Size = new System.Drawing.Size(457, 20);
            this.tbNomedoPet.TabIndex = 4;
            // 
            // tbNomedoCliente
            // 
            this.tbNomedoCliente.Location = new System.Drawing.Point(111, 16);
            this.tbNomedoCliente.Name = "tbNomedoCliente";
            this.tbNomedoCliente.Size = new System.Drawing.Size(458, 20);
            this.tbNomedoCliente.TabIndex = 3;
            // 
            // lbNomedoPet
            // 
            this.lbNomedoPet.AutoSize = true;
            this.lbNomedoPet.Location = new System.Drawing.Point(6, 79);
            this.lbNomedoPet.Name = "lbNomedoPet";
            this.lbNomedoPet.Size = new System.Drawing.Size(72, 13);
            this.lbNomedoPet.TabIndex = 2;
            this.lbNomedoPet.Text = "Nome do Pet:";
            // 
            // lbTelefoneCliente
            // 
            this.lbTelefoneCliente.AutoSize = true;
            this.lbTelefoneCliente.Location = new System.Drawing.Point(6, 47);
            this.lbTelefoneCliente.Name = "lbTelefoneCliente";
            this.lbTelefoneCliente.Size = new System.Drawing.Size(52, 13);
            this.lbTelefoneCliente.TabIndex = 1;
            this.lbTelefoneCliente.Text = "Telefone:";
            // 
            // lbNomedoCliente
            // 
            this.lbNomedoCliente.AutoSize = true;
            this.lbNomedoCliente.Location = new System.Drawing.Point(6, 16);
            this.lbNomedoCliente.Name = "lbNomedoCliente";
            this.lbNomedoCliente.Size = new System.Drawing.Size(38, 13);
            this.lbNomedoCliente.TabIndex = 0;
            this.lbNomedoCliente.Text = "Nome:";
            // 
            // gbSeleçãoListaCliente
            // 
            this.gbSeleçãoListaCliente.Controls.Add(this.dgvTelaClienteCadastrado);
            this.gbSeleçãoListaCliente.Location = new System.Drawing.Point(12, 213);
            this.gbSeleçãoListaCliente.Name = "gbSeleçãoListaCliente";
            this.gbSeleçãoListaCliente.Size = new System.Drawing.Size(776, 225);
            this.gbSeleçãoListaCliente.TabIndex = 1;
            this.gbSeleçãoListaCliente.TabStop = false;
            this.gbSeleçãoListaCliente.Text = "Lista de Clientes Cadastrados";
            // 
            // dgvTelaClienteCadastrado
            // 
            this.dgvTelaClienteCadastrado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTelaClienteCadastrado.Location = new System.Drawing.Point(8, 19);
            this.dgvTelaClienteCadastrado.Name = "dgvTelaClienteCadastrado";
            this.dgvTelaClienteCadastrado.Size = new System.Drawing.Size(762, 200);
            this.dgvTelaClienteCadastrado.TabIndex = 0;
            // 
            // FormClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gbSeleçãoListaCliente);
            this.Controls.Add(this.gbSeleçaoCadastroCliente);
            this.Name = "FormClientes";
            this.Text = "FormClientes";
            this.gbSeleçaoCadastroCliente.ResumeLayout(false);
            this.gbSeleçaoCadastroCliente.PerformLayout();
            this.gbSeleçãoListaCliente.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTelaClienteCadastrado)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbSeleçaoCadastroCliente;
        private System.Windows.Forms.Label lbNomedoPet;
        private System.Windows.Forms.Label lbTelefoneCliente;
        private System.Windows.Forms.Label lbNomedoCliente;
        private System.Windows.Forms.MaskedTextBox mtbTelefoneCliente;
        private System.Windows.Forms.TextBox tbNomedoPet;
        private System.Windows.Forms.TextBox tbNomedoCliente;
        private System.Windows.Forms.Button btnBuscarNome;
        private System.Windows.Forms.Button btnLimparCampos;
        private System.Windows.Forms.Button btnSalvarCliente;
        private System.Windows.Forms.GroupBox gbSeleçãoListaCliente;
        private System.Windows.Forms.DataGridView dgvTelaClienteCadastrado;
    }
}