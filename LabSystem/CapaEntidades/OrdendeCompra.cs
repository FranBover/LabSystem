using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    public class OrdendeCompra
    {
        public int idOrdCom { get; set; }
        public int IdProv { get; set; }
        public DateTime FechaOrdenCompra { get; set; }
        public Decimal Total { get; set; }
        public Decimal? Delivery { get; set; }
        public int? iva { get; set; }
        public Decimal? precioIva { get; set; }
        public string autorizacion { get; set; }
        public string instrucciones { get; set; }
    }
}
