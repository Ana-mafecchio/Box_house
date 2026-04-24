using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Box_house
{
    public class Produtos
    {
        public string NomeProduto { get; set; }
        public double ValorProduto { get; set; }
    

    public Produtos(string nomeproduto, double valorProduto)
        {
            NomeProduto = nomeproduto;
            ValorProduto = valorProduto;
        }
    }
}