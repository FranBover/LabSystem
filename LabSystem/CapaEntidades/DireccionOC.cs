using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    public class DireccionOC
    {
        public int idOc { get; set; }
        public int telefono { get; set; }
        public string direccion { get; set; }
        public string provincia { get; set; }
        public string ciudad { get; set; }
        public int codPostal { get; set; }
        public int tipo { get; set; }
    }
}
