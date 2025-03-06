using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    public class PedidoDetalle
    {
        private int idDetalle;
        private Pedido ped;
        private List<Producto> productos=new List<Producto>();
        private Producto prod;

        private string desc;
        private int Cantidad;
        private Decimal subTotal;

        //setters
        public void setidDetallePed(int idDetalle) { this.idDetalle = idDetalle; }
        public void setPedido(Pedido pedido) { this.ped = pedido; }
        public void setProd(Producto producto) { this.productos.Add(producto); }
        public void setProducto(Producto producto) { this.prod=producto; }
        public void setDesc(string descripcion) { this.desc = descripcion; }
        public void setCantidad(int cant) { this.Cantidad = cant; }
        public void setSubTotal(Decimal st) { this.subTotal = st; }

        //getters
        public int getIdDetalle() { return idDetalle; }
        public Pedido getPed() { return this.ped; }
        public List<Producto> getProductos() { return this.productos; }
        public Producto getProducto() { return this.prod; }
        public string getDescripcion() { return this.desc; }
        public int getCantidad() { return this.Cantidad; }
        public Decimal getSubTotal() { return this.subTotal; }
    }
}
