using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    public class estado_Producto
    {
        private int IdEP;
        private string descripcion;
        public void setDescripcion(string desc) { this.descripcion = desc; }

        public void SetId(int id) { this.IdEP = id; }

        //getters
        public int getIdDescPro() { return this.IdEP; }
        public string getDescPro() { return this.descripcion; }
    }
}
