using CapaDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocios
{
    public class OrdendeCompraNegocio
    {
        public int InsertarOrenComp(OrdendeCompra oc)
        {
            int idOc = 0;
            OrdenCompraDatos ordenCompraDatos = new OrdenCompraDatos();
            return idOc = ordenCompraDatos.insertarOrdenCompra(oc); 
        }

        public void InsertarDirecciones(DireccionOC dir) 
        {
            OrdenCompraDatos ordenCompraDatos = new OrdenCompraDatos();
            ordenCompraDatos.insertarDireccionDeOC(dir);
        }

        public int UpdateOrenComp(OrdendeCompra oc)
        {
            int idOc = 0;
            OrdenCompraDatos ordenCompraDatos = new OrdenCompraDatos();
            return idOc = ordenCompraDatos.UpdateOrdenCompra(oc);
        }

        public void InsertDetalleOC(OrdenDeCompraDetalle det)
        {
            OrdenCompraDatos ordenCompraDatos = new OrdenCompraDatos();
            ordenCompraDatos.insertarDetalleOrdenCompra(det);
        }
    }
}
