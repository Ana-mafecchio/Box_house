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

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
