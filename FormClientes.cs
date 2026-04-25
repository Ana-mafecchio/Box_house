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
    public partial class FormClientes : Form
    {
        BindingList<Cliente> listaclientesRegistrados = new BindingList<Cliente>();
        public FormClientes()
        {
            InitializeComponent();

           dgvTelaClienteCadastrado.DataSource = listaclientesRegistrados;

        }
        private void fnLimparForms()
        {
            tbNomedoCliente.Text = "";
            mtbTelefoneCliente.Text = "";
            tbNomedoPet.Text = "";
            
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {


        }

        private void btnLimparCampos_Click(object sender, EventArgs e)
        {
            fnLimparForms();
        }

        private void btnSalvarCliente_Click(object sender, EventArgs e)
        {
            string guardarnomecliente = tbNomedoCliente.Text;
            string guardatelefonecliente = mtbTelefoneCliente.Text;
            string guardanomepet = tbNomedoPet.Text;

          

            bool nomeclientejafoicadastrado = listaclientesRegistrados.Any(p => p.nomedoCliente.ToLower() == guardarnomecliente);
            bool nometelefonejafoicadastrado = listaclientesRegistrados.Any(p => p.telefoneCliente.ToLower() == guardatelefonecliente);

            if (nomeclientejafoicadastrado == false && nometelefonejafoicadastrado == false)
            {
                Cliente registroCliente = new Cliente(guardarnomecliente, guardatelefonecliente, guardanomepet);
                listaclientesRegistrados.Add(registroCliente);
            } 
                     
        }

        private void btnBuscarNome_Click(object sender, EventArgs e)
        {
            string armazenarnome = tbNomedoCliente.Text;

        }
    }
}
