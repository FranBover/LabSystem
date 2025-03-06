using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    public class Producto
    {
        private int idProv;
        private Proveedor provProducto;
        private int idProducto;
        private TipoProducto tp;
        private estado_Producto ep;
        private string codigoProducto;
        private string descripcion;
        private DateTime FechaIngreso;
        private DateTime FechaVTO;
        private Decimal PrecioCompra;
        private string lote;
        private Stock stock;
        private Decimal preVenPub;
        private Decimal preVenPriv;

        //getters
        public int getIdProd() { return this.idProducto; }
        public int getIdProv() { return this.idProv; }
        public string getCodProd() { return this.codigoProducto; }
        public string getDescProd() { return this.descripcion; }
        public DateTime getFechaIngreso() { return this.FechaIngreso.Date; }
        public DateTime getFechaVTO() { return this.FechaVTO.Date; }
        public Decimal getPrecioCompra() { return this.PrecioCompra; }
        public Decimal getPrecioVentPub() { return this.preVenPub; }
        public Decimal getPrecioVentPriv() { return this.preVenPriv; }
        public string getLote() { return this.lote; }
        public Proveedor getProveedor() { return this.provProducto; }
        public TipoProducto getTipo() { return this.tp; }
        public estado_Producto getEstado() { return this.ep; }
        public Stock getStock() { return this.stock; }

        //setters

        public void setIdProd(int idProducto) { this.idProducto= idProducto; }
        public void setCodProd(string codigoProducto) { this.codigoProducto= codigoProducto; }
        public void setDescProd(string descripcion) { this.descripcion= descripcion; }
        public void  setFechaIngreso(DateTime FechaIngreso) { this.FechaIngreso= FechaIngreso; }
        public void  setFechaVTO(DateTime FechaVTO) { this.FechaVTO= FechaVTO; }
        public void setPrecioCompra(Decimal PrecioCompra) { this.PrecioCompra= PrecioCompra; }
        public void setPrecioVentaPub(Decimal PrecioVenta) { this.preVenPub = PrecioVenta; }
        public void setPrecioVentaPriv(Decimal PrecioVenta) { this.preVenPriv = PrecioVenta; }
        public void setLote(string lote) { this.lote= lote; }
        public void setProveedor(Proveedor prov) { this.provProducto = prov; }
        public void setTipo(TipoProducto tipo) { this.tp = tipo; }
        public void setEstado(estado_Producto estado) { this.ep = estado; }
        public void setStock(Stock st) { this.stock = st; }
    }
}
