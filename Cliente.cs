using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Box_house
{
    public class Cliente
    {
        public string nomedoCliente { get; set; }
        public string telefoneCliente { get; set; }
        public string nomePet { get; set; }


        public Cliente(string nomedocliente, string telefonecliente, string nomepet)
        {
            
            nomedoCliente = nomedocliente;
            telefoneCliente = telefonecliente;
            nomePet = nomepet;

        }
    }
}