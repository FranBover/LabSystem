using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    public class CondicionIva
    {
        private int IDIva { get; set; }
        private string DescIva { get; set; }

        //setters
        public void setidIva(int idIva) { this.IDIva = idIva; }
        public void setDesc(string DescIva) { this.DescIva = DescIva; }

        //getters
        public int getIdIva() { return IDIva; }

        public string getDescIva() { return DescIva; }

    }
}
