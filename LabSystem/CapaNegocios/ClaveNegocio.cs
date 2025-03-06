using CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocios
{
    public class ClaveNegocio
    {
        public void AbrirClave()
        {
            ClaveDatos cd = new ClaveDatos();
            cd.AbrirClave();
        }

        public void CerrarClave()
        {
            ClaveDatos cd = new ClaveDatos();
            cd.CerrarClave();
        }
    }
}
