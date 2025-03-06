using CapaDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocios
{
    public class ProveedorNegocio
    {
        public List<Proveedor> listarProveedores()
        {
            ProveedorDatos proveedor = new ProveedorDatos();
            List<Proveedor> proveedores = proveedor.getAllProveedores();
            return proveedores;
        }

        public List<Proveedor> buscarProvedores(string nombre)
        {
            ProveedorDatos proveedor = new ProveedorDatos();
            List<Proveedor> proveedores = proveedor.getProveedores(nombre);
            return proveedores;
        }
        public int insertar(Proveedor pro)
        {
            ProveedorDatos proveedorDatos = new ProveedorDatos();
            return proveedorDatos.insertarProveedor(pro);
        }

        public void ProveedorDelete(int id)
        {
            ProveedorDatos proveedorDatos = new ProveedorDatos();
            proveedorDatos.proveedoreDelete(id);
        }

        public void ProveedorUpdate(Proveedor pro)
        {
            ProveedorDatos proveedorDatos = new ProveedorDatos();
            proveedorDatos.proveedorUpdate(pro);
        }
    }
}
