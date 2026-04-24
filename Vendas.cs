using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Box_house
{
    public partial class Vendas : Form
    {
        BindingList<Produtos> listaprodutos = new BindingList<Produtos>();
        double valortotal = 0;
        public Vendas()
        {
            InitializeComponent();
           
            Produtos produto1 = new Produtos("ração", 140);
            Produtos produto2 = new Produtos("brinquedo", 20);
            Produtos produto3 = new Produtos("coleira", 10);

            listaprodutos.Add(produto1);
            listaprodutos.Add(produto2);
            listaprodutos.Add(produto3);
            dgvItensdeVenda.Columns.Add("coluna1", "Nome do produto");
            dgvItensdeVenda.Columns.Add("coluna2", "Quantidade do Produto");

         
        }

        private void lbProdutoLugarIndicador_Click(object sender, EventArgs e)
        {
            
        }

        private void btn_Click(object sender, EventArgs e)
        {
          string nomeproduto = cbProduto.Text;
          int qntdproduto = (int)numQntdproduto.Value;
          dgvItensdeVenda.Rows.Add(nomeproduto, qntdproduto);
            if (qntdproduto > 0 && nomeproduto != string.Empty)
            {
               
            Produtos validarqualoproduto = listaprodutos.FirstOrDefault(fn => fn.NomeProduto == nomeproduto);
                double valorproduto = validarqualoproduto.ValorProduto;
                valortotal = valortotal + (valorproduto * qntdproduto);
                lbResultadoPedido.Text = $"R$ {valortotal}";
            } 
        }
    }
}
