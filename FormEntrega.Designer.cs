namespace Box_house
{
    partial class FormEntrega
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.gbListaEntrega = new System.Windows.Forms.GroupBox();
            this.cbSelecaoCliente = new System.Windows.Forms.ComboBox();
            this.cbStatusAtualEntrega = new System.Windows.Forms.ComboBox();
            this.tbEnderecoEntrega = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lbEnderecoEntrega = new System.Windows.Forms.Label();
            this.lbStatusAtual = new System.Windows.Forms.Label();
            this.dgvTelaEntregasCadastradas = new System.Windows.Forms.DataGridView();
            this.btnAdicionarEntrega = new System.Windows.Forms.Button();
            this.btnLimparCamposEntrega = new System.Windows.Forms.Button();
            this.btnAtualizarStatusEntrega = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.gbListaEntrega.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTelaEntregasCadastradas)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnAtualizarStatusEntrega);
            this.groupBox1.Controls.Add(this.btnLimparCamposEntrega);
            this.groupBox1.Controls.Add(this.btnAdicionarEntrega);
            this.groupBox1.Controls.Add(this.lbStatusAtual);
            this.groupBox1.Controls.Add(this.lbEnderecoEntrega);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.tbEnderecoEntrega);
            this.groupBox1.Controls.Add(this.cbStatusAtualEntrega);
            this.groupBox1.Controls.Add(this.cbSelecaoCliente);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(777, 205);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Gerenciar Entregas de Pedidos";
            // 
            // gbListaEntrega
            // 
            this.gbListaEntrega.Controls.Add(this.dgvTelaEntregasCadastradas);
            this.gbListaEntrega.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbListaEntrega.Location = new System.Drawing.Point(12, 223);
            this.gbListaEntrega.Name = "gbListaEntrega";
            this.gbListaEntrega.Size = new System.Drawing.Size(777, 215);
            this.gbListaEntrega.TabIndex = 1;
            this.gbListaEntrega.TabStop = false;
            this.gbListaEntrega.Text = "Lista de Entregas Cadastradas";
            // 
            // cbSelecaoCliente
            // 
            this.cbSelecaoCliente.FormattingEnabled = true;
            this.cbSelecaoCliente.Location = new System.Drawing.Point(162, 21);
            this.cbSelecaoCliente.Name = "cbSelecaoCliente";
            this.cbSelecaoCliente.Size = new System.Drawing.Size(609, 24);
            this.cbSelecaoCliente.TabIndex = 3;
            // 
            // cbStatusAtualEntrega
            // 
            this.cbStatusAtualEntrega.FormattingEnabled = true;
            this.cbStatusAtualEntrega.Location = new System.Drawing.Point(162, 98);
            this.cbStatusAtualEntrega.Name = "cbStatusAtualEntrega";
            this.cbStatusAtualEntrega.Size = new System.Drawing.Size(609, 24);
            this.cbStatusAtualEntrega.TabIndex = 4;
            // 
            // tbEnderecoEntrega
            // 
            this.tbEnderecoEntrega.Location = new System.Drawing.Point(162, 59);
            this.tbEnderecoEntrega.Name = "tbEnderecoEntrega";
            this.tbEnderecoEntrega.Size = new System.Drawing.Size(609, 22);
            this.tbEnderecoEntrega.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "Selecionar Cliente:";
            // 
            // lbEnderecoEntrega
            // 
            this.lbEnderecoEntrega.AutoSize = true;
            this.lbEnderecoEntrega.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbEnderecoEntrega.Location = new System.Drawing.Point(6, 59);
            this.lbEnderecoEntrega.Name = "lbEnderecoEntrega";
            this.lbEnderecoEntrega.Size = new System.Drawing.Size(138, 16);
            this.lbEnderecoEntrega.TabIndex = 7;
            this.lbEnderecoEntrega.Text = "Endereço de Entrega:";
            // 
            // lbStatusAtual
            // 
            this.lbStatusAtual.AutoSize = true;
            this.lbStatusAtual.Location = new System.Drawing.Point(6, 98);
            this.lbStatusAtual.Name = "lbStatusAtual";
            this.lbStatusAtual.Size = new System.Drawing.Size(80, 16);
            this.lbStatusAtual.TabIndex = 8;
            this.lbStatusAtual.Text = "Status Atual:";
            // 
            // dgvTelaEntregasCadastradas
            // 
            this.dgvTelaEntregasCadastradas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTelaEntregasCadastradas.Location = new System.Drawing.Point(6, 21);
            this.dgvTelaEntregasCadastradas.Name = "dgvTelaEntregasCadastradas";
            this.dgvTelaEntregasCadastradas.Size = new System.Drawing.Size(762, 187);
            this.dgvTelaEntregasCadastradas.TabIndex = 0;
            // 
            // btnAdicionarEntrega
            // 
            this.btnAdicionarEntrega.Location = new System.Drawing.Point(88, 157);
            this.btnAdicionarEntrega.Name = "btnAdicionarEntrega";
            this.btnAdicionarEntrega.Size = new System.Drawing.Size(191, 32);
            this.btnAdicionarEntrega.TabIndex = 9;
            this.btnAdicionarEntrega.Text = "Adicionar Entrega";
            this.btnAdicionarEntrega.UseVisualStyleBackColor = true;
            // 
            // btnLimparCamposEntrega
            // 
            this.btnLimparCamposEntrega.Location = new System.Drawing.Point(285, 157);
            this.btnLimparCamposEntrega.Name = "btnLimparCamposEntrega";
            this.btnLimparCamposEntrega.Size = new System.Drawing.Size(191, 32);
            this.btnLimparCamposEntrega.TabIndex = 10;
            this.btnLimparCamposEntrega.Text = "Limpar Campos";
            this.btnLimparCamposEntrega.UseVisualStyleBackColor = true;
            // 
            // btnAtualizarStatusEntrega
            // 
            this.btnAtualizarStatusEntrega.Location = new System.Drawing.Point(482, 157);
            this.btnAtualizarStatusEntrega.Name = "btnAtualizarStatusEntrega";
            this.btnAtualizarStatusEntrega.Size = new System.Drawing.Size(191, 32);
            this.btnAtualizarStatusEntrega.TabIndex = 11;
            this.btnAtualizarStatusEntrega.Text = "Atualizar Status Selecionado";
            this.btnAtualizarStatusEntrega.UseVisualStyleBackColor = true;
            this.btnAtualizarStatusEntrega.Click += new System.EventHandler(this.btnAtualizarStatusEntrega_Click);
            // 
            // FormEntrega
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gbListaEntrega);
            this.Controls.Add(this.groupBox1);
            this.Name = "FormEntrega";
            this.Text = "FormEntrega";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.gbListaEntrega.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTelaEntregasCadastradas)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox gbListaEntrega;
        private System.Windows.Forms.TextBox tbEnderecoEntrega;
        private System.Windows.Forms.ComboBox cbStatusAtualEntrega;
        private System.Windows.Forms.ComboBox cbSelecaoCliente;
        private System.Windows.Forms.Label lbStatusAtual;
        private System.Windows.Forms.Label lbEnderecoEntrega;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvTelaEntregasCadastradas;
        private System.Windows.Forms.Button btnAtualizarStatusEntrega;
        private System.Windows.Forms.Button btnLimparCamposEntrega;
        private System.Windows.Forms.Button btnAdicionarEntrega;
    }
}