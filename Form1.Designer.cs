namespace Box_house
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnControleVendasProd = new System.Windows.Forms.Button();
            this.btnCadastrarClientes = new System.Windows.Forms.Button();
            this.btnControleEntregas = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnControleVendasProd
            // 
            this.btnControleVendasProd.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnControleVendasProd.Location = new System.Drawing.Point(153, 135);
            this.btnControleVendasProd.Name = "btnControleVendasProd";
            this.btnControleVendasProd.Size = new System.Drawing.Size(218, 82);
            this.btnControleVendasProd.TabIndex = 0;
            this.btnControleVendasProd.Text = "Nova Venda";
            this.btnControleVendasProd.UseVisualStyleBackColor = true;
            this.btnControleVendasProd.Click += new System.EventHandler(this.btnControleVendasProd_Click);
            // 
            // btnCadastrarClientes
            // 
            this.btnCadastrarClientes.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCadastrarClientes.Location = new System.Drawing.Point(391, 135);
            this.btnCadastrarClientes.Name = "btnCadastrarClientes";
            this.btnCadastrarClientes.Size = new System.Drawing.Size(204, 82);
            this.btnCadastrarClientes.TabIndex = 1;
            this.btnCadastrarClientes.Text = "Cadastrar Clientes";
            this.btnCadastrarClientes.UseVisualStyleBackColor = true;
            this.btnCadastrarClientes.Click += new System.EventHandler(this.btnCadastrarClientes_Click);
            // 
            // btnControleEntregas
            // 
            this.btnControleEntregas.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnControleEntregas.Location = new System.Drawing.Point(154, 223);
            this.btnControleEntregas.Name = "btnControleEntregas";
            this.btnControleEntregas.Size = new System.Drawing.Size(217, 82);
            this.btnControleEntregas.TabIndex = 2;
            this.btnControleEntregas.Text = "Controle de Entregas";
            this.btnControleEntregas.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Location = new System.Drawing.Point(391, 224);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(204, 81);
            this.button4.TabIndex = 3;
            this.button4.Text = "FECHAR SISTEMA";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.btnControleEntregas);
            this.Controls.Add(this.btnCadastrarClientes);
            this.Controls.Add(this.btnControleVendasProd);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnControleVendasProd;
        private System.Windows.Forms.Button btnCadastrarClientes;
        private System.Windows.Forms.Button btnControleEntregas;
        private System.Windows.Forms.Button button4;
    }
}

