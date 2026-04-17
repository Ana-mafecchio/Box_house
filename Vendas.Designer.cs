namespace Box_house
{
    partial class Vendas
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
            this.btn = new System.Windows.Forms.Button();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.lbQntdLugarIndicado = new System.Windows.Forms.Label();
            this.lbProdutoLugarIndicador = new System.Windows.Forms.Label();
            this.cbProduto = new System.Windows.Forms.ComboBox();
            this.gbGrupoItensPedidos = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnFinalizarPedido = new System.Windows.Forms.Button();
            this.lbTotalPedido = new System.Windows.Forms.Label();
            this.lbResultadoPedido = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.gbGrupoItensPedidos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn);
            this.groupBox1.Controls.Add(this.numericUpDown1);
            this.groupBox1.Controls.Add(this.lbQntdLugarIndicado);
            this.groupBox1.Controls.Add(this.lbProdutoLugarIndicador);
            this.groupBox1.Controls.Add(this.cbProduto);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(776, 152);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Seleção de Produto";
            // 
            // btn
            // 
            this.btn.Location = new System.Drawing.Point(695, 123);
            this.btn.Name = "btn";
            this.btn.Size = new System.Drawing.Size(75, 23);
            this.btn.TabIndex = 4;
            this.btn.Text = "Adicionar Item";
            this.btn.UseVisualStyleBackColor = true;
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(84, 73);
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(120, 20);
            this.numericUpDown1.TabIndex = 3;
            // 
            // lbQntdLugarIndicado
            // 
            this.lbQntdLugarIndicado.AutoSize = true;
            this.lbQntdLugarIndicado.Location = new System.Drawing.Point(6, 73);
            this.lbQntdLugarIndicado.Name = "lbQntdLugarIndicado";
            this.lbQntdLugarIndicado.Size = new System.Drawing.Size(65, 13);
            this.lbQntdLugarIndicado.TabIndex = 2;
            this.lbQntdLugarIndicado.Text = "Quantidade:";
            // 
            // lbProdutoLugarIndicador
            // 
            this.lbProdutoLugarIndicador.AutoSize = true;
            this.lbProdutoLugarIndicador.Location = new System.Drawing.Point(6, 36);
            this.lbProdutoLugarIndicador.Name = "lbProdutoLugarIndicador";
            this.lbProdutoLugarIndicador.Size = new System.Drawing.Size(47, 13);
            this.lbProdutoLugarIndicador.TabIndex = 1;
            this.lbProdutoLugarIndicador.Text = "Produto:";
            this.lbProdutoLugarIndicador.Click += new System.EventHandler(this.lbProdutoLugarIndicador_Click);
            // 
            // cbProduto
            // 
            this.cbProduto.FormattingEnabled = true;
            this.cbProduto.Location = new System.Drawing.Point(84, 36);
            this.cbProduto.Name = "cbProduto";
            this.cbProduto.Size = new System.Drawing.Size(593, 21);
            this.cbProduto.TabIndex = 0;
            // 
            // gbGrupoItensPedidos
            // 
            this.gbGrupoItensPedidos.Controls.Add(this.dataGridView1);
            this.gbGrupoItensPedidos.Location = new System.Drawing.Point(12, 197);
            this.gbGrupoItensPedidos.Name = "gbGrupoItensPedidos";
            this.gbGrupoItensPedidos.Size = new System.Drawing.Size(770, 197);
            this.gbGrupoItensPedidos.TabIndex = 1;
            this.gbGrupoItensPedidos.TabStop = false;
            this.gbGrupoItensPedidos.Text = "Itens do Pedido";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(6, 19);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(758, 172);
            this.dataGridView1.TabIndex = 0;
            // 
            // btnFinalizarPedido
            // 
            this.btnFinalizarPedido.Location = new System.Drawing.Point(682, 400);
            this.btnFinalizarPedido.Name = "btnFinalizarPedido";
            this.btnFinalizarPedido.Size = new System.Drawing.Size(100, 23);
            this.btnFinalizarPedido.TabIndex = 2;
            this.btnFinalizarPedido.Text = "Finalizar Pedido";
            this.btnFinalizarPedido.UseVisualStyleBackColor = true;
            // 
            // lbTotalPedido
            // 
            this.lbTotalPedido.AutoSize = true;
            this.lbTotalPedido.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalPedido.Location = new System.Drawing.Point(14, 400);
            this.lbTotalPedido.Name = "lbTotalPedido";
            this.lbTotalPedido.Size = new System.Drawing.Size(208, 25);
            this.lbTotalPedido.TabIndex = 3;
            this.lbTotalPedido.Text = "TOTAL DO PEDIDO:";
            // 
            // lbResultadoPedido
            // 
            this.lbResultadoPedido.AutoSize = true;
            this.lbResultadoPedido.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbResultadoPedido.Location = new System.Drawing.Point(228, 400);
            this.lbResultadoPedido.Name = "lbResultadoPedido";
            this.lbResultadoPedido.Size = new System.Drawing.Size(80, 24);
            this.lbResultadoPedido.TabIndex = 4;
            this.lbResultadoPedido.Text = "R$ 0,00";
            // 
            // Vendas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbResultadoPedido);
            this.Controls.Add(this.lbTotalPedido);
            this.Controls.Add(this.btnFinalizarPedido);
            this.Controls.Add(this.gbGrupoItensPedidos);
            this.Controls.Add(this.groupBox1);
            this.Name = "Vendas";
            this.Text = "Vendas";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.gbGrupoItensPedidos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Label lbQntdLugarIndicado;
        private System.Windows.Forms.Label lbProdutoLugarIndicador;
        private System.Windows.Forms.ComboBox cbProduto;
        private System.Windows.Forms.GroupBox gbGrupoItensPedidos;
        private System.Windows.Forms.Button btnFinalizarPedido;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lbTotalPedido;
        private System.Windows.Forms.Label lbResultadoPedido;
    }
}