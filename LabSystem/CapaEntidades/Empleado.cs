using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    public class Empleado
    {
        public int id { get; set; }
        public string apellido { get; set; }
        public long dni { get; set; }
        public string nombre { get; set; }
        public string email { get; set; }
        public long telefono { get; set; }
    }
}
