using CapaDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocios
{
    public class ProductoNegocio
    {
        public void insertar(Producto prod)
        {
            ProductoDatos pd = new ProductoDatos();
            pd.insertarProducto(prod);
        }

        public List<Producto> getAllProductos() 
        {
            ProductoDatos pd = new ProductoDatos();
            List<Producto> productos = pd.getAllProductos();
            return productos;
        }

        public List<Producto> BuscarProductos(string nombre)
        {
            ProductoDatos pd = new ProductoDatos();
            List<Producto> productos = pd.buscarProductos(nombre);
            return productos;
        }
        public void eliminarproducto(int id) 
        {
            ProductoDatos pd = new ProductoDatos();
            pd.productosDelete(id);
        }

        public void Modificar(Producto prod)
        {
            ProductoDatos pd = new ProductoDatos();
            pd.ProductosUpdate(prod);
        }

        public List<Producto> BuscarProductosProv(int id)
        {
            ProductoDatos pd = new ProductoDatos();
            List<Producto> productos = pd.buscarProductosProv(id);
            return productos;
        }
    }
}
