using CapaDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocios
{
    public class VentaNegocio
    {
        public int InsertarVenta(Ventas venta)
        {
            VentaDatos ven = new VentaDatos();
            return ven.insertarVenta(venta);
        }
    }
}
