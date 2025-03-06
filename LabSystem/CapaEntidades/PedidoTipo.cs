using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    public class PedidoTipo
    {
        private int id;
        private string descripcion;

        public void setId(int idt) { this.id = idt; }
        public void setdesc(string desc) { this.descripcion = desc; }

        public int getId() { return this.id; } 
        public string getDescripcion() {  return this.descripcion; }
    }
}
