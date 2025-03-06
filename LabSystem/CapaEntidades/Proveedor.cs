using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    public class Proveedor
    {
        private int id { get; set; }
        private string desc { get; set; }
        private long cuit { get; set; }
        private string nombre { get; set; }

        //setters
        public void setId(int id) { this.id = id; }
        public void setDesc(string desc) { this.desc = desc; }
        public void setcuit(long cuit) { this.cuit = cuit; }
        public void setnombre(string nombre) { this.nombre = nombre; }

        //getters
        public int getId() { return this.id; }
        public string getDesc() { return this.desc; }
        public long getcuit() { return this.cuit; }
        public string getnombre() { return this.nombre; }
    }
}
