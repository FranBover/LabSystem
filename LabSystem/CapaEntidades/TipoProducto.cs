using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    public class TipoProducto
    {
        private int IdTipoProd { get; set; }
        private string DescTipo { get; set; }

        public void setIdTipo(int id) { this.IdTipoProd = id; }
        public void setDescTipoProd(string desc) { this.DescTipo = desc; }

        //getters
        public int getIdTipoPro() { return this.IdTipoProd; }
        public string getDescTipoPro() { return this.DescTipo; }
    }
}
