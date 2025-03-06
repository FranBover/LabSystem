using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    public class OrdenDeCompraDetalle
    {
        public int idDetalle { get; set; }
        public int idOrdcom { get; set; }
        public int idProv { get; set; }
        public int idProd { get; set; }
        public int cantidad { get; set; }
        public Decimal precio { get; set; }
        public Decimal total { get; set; }

    }
}
