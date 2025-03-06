using System;
using CapaDatos;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidades;

namespace CapaNegocios
{
    public class CondicionIvaNegocio
    {
        public List<CondicionIva> listarIva()
        {
            CondicionIvaDatos condicionivadatos = new CondicionIvaDatos();

            List<CondicionIva> lista = condicionivadatos.getCondIva();
            return lista;
        }
    }
}
