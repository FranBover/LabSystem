using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    public class Stock
    {
        private int ID_STOCK;
        private int ID_PROV;
        public int ID_PRODUCTO;
        public int CANTIDAD;
        public int CANTIDAD_MIN;

        public void setIdStock(int id) { this.ID_STOCK = id; }
        public void setIdProv(int idProv) { this.ID_PROV = idProv; }
        public void setIdProd(int idProd) { this.ID_PRODUCTO = idProd; }
        public void setCantidad(int cantidad) { this.CANTIDAD = cantidad; }
        public void setCantiMin(int minima) { this.CANTIDAD_MIN = minima; }

        //getters
        public int getIdStock() { return this.ID_STOCK; }
        public int getIdProv() { return this.ID_PROV; }
        public int getIdProd() { return this.ID_PRODUCTO; }
        public int getCantidad() { return this.CANTIDAD; }
        public int getCantiMin() { return this.CANTIDAD_MIN; }
    }
}
