using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    public class Ventas
    {
        public int idVenta { get; set; }
        public int idCliente { get; set; }
        public int idped { get; set; }
        public DateTime fechaVenta { get; set; }
        public DateTime fechaPago { get; set; }
        public DateTime fechaConfirmacion { get; set; }
        public int idPago { get; set; }
        public int idEstadoven { get; set; }
        public Decimal total { get; set; }
        public int idEmp { get; set; }
        public Decimal instalacion { get; set; }
        public Decimal viatico { get; set;}
        public int IVA { get; set; }
        public Decimal precioIVA { get; set; }
    }
}
