using CapaDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocios
{
    public class EmpleadoNegocio
    {
        public int insertar(Empleado emp)
        {
            EmpleadoDatos empDatos = new EmpleadoDatos();
            return empDatos.insertarEmpleado(emp);
        }
    }
}
