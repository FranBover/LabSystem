using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class ProductoDatos
    {
        
        public List<Producto> getAllProductos()
        {
            List<Producto> lista = new List<Producto>();

            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(conString))
            {
                SqlCommand comando = new SqlCommand("selectProductosALL", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                try
                {
                    conexion.Open();
                    SqlDataReader reader = comando.ExecuteReader();

                    while (reader.Read())
                    {
                        Producto pd = new Producto();
                        pd.setIdProd(Convert.ToInt32(reader["ID_PRODUCTO"]));

                        Proveedor proveedor = new Proveedor();
                        proveedor.setId(Convert.ToInt32(reader["ID_PROV"]));
                        proveedor.setnombre(Convert.ToString(reader["NOMBRE_PROV"]));

                        pd.setProveedor(proveedor);

                        TipoProducto tipo = new TipoProducto();
                        tipo.setIdTipo(Convert.ToInt32(reader["ID_TIPO"]));
                        tipo.setDescTipoProd(Convert.ToString(reader["DESC"]));

                        pd.setTipo(tipo);

                        estado_Producto estado = new estado_Producto();
                        estado.SetId(Convert.ToInt32(reader["IdEstado"]));
                        estado.setDescripcion(Convert.ToString(reader["DescEstado"]));

                        pd.setEstado(estado);

                        pd.setDescProd(Convert.ToString(reader["DESCRIPCION"]));
                        pd.setCodProd(Convert.ToString(reader["COD_PROD"]));
                        pd.setFechaIngreso(Convert.ToDateTime(reader["FECHA_INGRESO"]));
                        pd.setFechaVTO(Convert.ToDateTime(reader["FECHA_VTO"]));
                        pd.setPrecioCompra(Convert.ToDecimal(reader["PRECIO_COMPRA"]));
                        pd.setLote(Convert.ToString(reader["LOTE"]));

                        Stock st = new Stock();
                        st.setIdStock(Convert.ToInt32(reader["ID_STOCK"]));
                        st.setCantidad(Convert.ToInt32(reader["CANTIDAD"]));
                        pd.setStock(st);
                        if (reader["PrecioVentaPub"].GetType() != typeof(DBNull))
                        {
                            pd.setPrecioVentaPub(Convert.ToDecimal(reader["PrecioVentaPub"]));
                        }
                        else { pd.setPrecioVentaPub(0); }
                        if (reader["PrecioVentaPriv"].GetType() != typeof(DBNull))
                        {
                            pd.setPrecioVentaPriv(Convert.ToDecimal(reader["PrecioVentaPriv"]));
                        }
                        else { pd.setPrecioVentaPriv(0); }

                        

                        lista.Add(pd);
                    }
                    reader.Close();
                }
                catch (Exception)
                {
                    throw;
                }

            }
            return lista;
        }

        public List<Producto> buscarProductos(string nombre)
        {
            List<Producto> lista = new List<Producto>();

            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(conString))
            {
                SqlCommand comando = new SqlCommand("selectProductos", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@nom", nombre);

                try
                {
                    conexion.Open();
                    SqlDataReader reader = comando.ExecuteReader();

                    while (reader.Read())
                    {
                        Producto pd = new Producto();
                        pd.setIdProd(Convert.ToInt32(reader["ID_PRODUCTO"]));

                        Proveedor proveedor = new Proveedor();
                        proveedor.setId(Convert.ToInt32(reader["ID_PROV"]));
                        proveedor.setnombre(Convert.ToString(reader["NOMBRE_PROV"]));

                        pd.setProveedor(proveedor);

                        TipoProducto tipo = new TipoProducto();
                        tipo.setIdTipo(Convert.ToInt32(reader["ID_TIPO"]));
                        tipo.setDescTipoProd(Convert.ToString(reader["DESC"]));

                        pd.setTipo(tipo);

                        estado_Producto estado = new estado_Producto();
                        estado.SetId(Convert.ToInt32(reader["IdEstado"]));
                        estado.setDescripcion(Convert.ToString(reader["DescEstado"]));

                        pd.setEstado(estado);

                        pd.setDescProd(Convert.ToString(reader["DESCRIPCION"]));
                        pd.setCodProd(Convert.ToString(reader["COD_PROD"]));
                        pd.setFechaIngreso(Convert.ToDateTime(reader["FECHA_INGRESO"]));
                        pd.setFechaVTO(Convert.ToDateTime(reader["FECHA_VTO"]));
                        pd.setPrecioCompra(Convert.ToDecimal(reader["PRECIO_COMPRA"]));
                        pd.setLote(Convert.ToString(reader["LOTE"]));
                        Stock st = new Stock();
                        st.setIdStock(Convert.ToInt32(reader["ID_STOCK"]));
                        st.setCantidad(Convert.ToInt32(reader["CANTIDAD"]));
                        pd.setStock(st);
                        pd.setPrecioVentaPub(Convert.ToDecimal(reader["PrecioVentaPub"]));
                        pd.setPrecioVentaPriv(Convert.ToDecimal(reader["PrecioVentaPriv"]));

                        lista.Add(pd);
                    }
                    reader.Close();
                }
                catch (Exception)
                {
                    throw;
                }

            }
            return lista;
        }
        public void insertarProducto(Producto prod)
        {
            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(conString))
            {
                SqlCommand comando = new SqlCommand("InsertProducto", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@idProv", prod.getProveedor().getId());
                comando.Parameters.AddWithValue("@idTipo", prod.getTipo().getIdTipoPro());
                if (prod.getTipo().getIdTipoPro() == 1) { comando.Parameters.AddWithValue("@idEstado", 2); }else 
                { comando.Parameters.AddWithValue("@idEstado", 1); }

                comando.Parameters.AddWithValue("@codigo", prod.getCodProd());
                comando.Parameters.AddWithValue("@descripcion", prod.getDescProd());
                comando.Parameters.AddWithValue("@fechaIngreso", prod.getFechaIngreso());
                comando.Parameters.AddWithValue("@fechaVto", prod.getFechaVTO());
                comando.Parameters.AddWithValue("@precioCompra", prod.getPrecioCompra());
                comando.Parameters.AddWithValue("@lote", prod.getLote());
                comando.Parameters.AddWithValue("@cantidad", prod.getStock().getCantidad());
                comando.Parameters.AddWithValue("@precioVentaPub", prod.getPrecioVentPub());
                comando.Parameters.AddWithValue("@precioVentaPriv", prod.getPrecioVentPriv());
                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
                catch (Exception)
                {
                    throw;
                }
            }

        }

        public void productosDelete(int id)
        {
            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;
            using (SqlConnection conexion = new SqlConnection(conString))
            {
                SqlCommand comando = new SqlCommand("deleteProductos", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@id", id);


                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
                catch (Exception)
                {
                    throw;
                }
            }

        }

        public void ProductosUpdate(Producto pd)
        {
            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;
            using (SqlConnection conexion = new SqlConnection(conString))
            {
                SqlCommand comando = new SqlCommand("updateProductos", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@id", pd.getIdProd());
                comando.Parameters.AddWithValue("@idProv", pd.getProveedor().getId());
                comando.Parameters.AddWithValue("@idTipo", pd.getTipo().getIdTipoPro());
                comando.Parameters.AddWithValue("@codigo", pd.getCodProd());
                comando.Parameters.AddWithValue("@descripcion", pd.getDescProd());
                comando.Parameters.AddWithValue("@fechaVto", pd.getFechaVTO());
                comando.Parameters.AddWithValue("@precioCompra", pd.getPrecioCompra());
                comando.Parameters.AddWithValue("@lote", pd.getLote());
                comando.Parameters.AddWithValue("@idStock", pd.getStock().getIdStock());
                comando.Parameters.AddWithValue("@cantidad", pd.getStock().getCantidad());
                comando.Parameters.AddWithValue("@preVentPub", pd.getPrecioVentPub());
                comando.Parameters.AddWithValue("@preVentPriv", pd.getPrecioVentPriv());

                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
                catch (Exception)
                {
                    throw;
                }
            }

        }

        public List<Producto> buscarProductosProv(int id)
        {
            List<Producto> lista = new List<Producto>();

            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(conString))
            {
                SqlCommand comando = new SqlCommand("selectProductosProveedor", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@idProv", id);

                try
                {
                    conexion.Open();
                    SqlDataReader reader = comando.ExecuteReader();

                    while (reader.Read())
                    {
                        Producto pd = new Producto();
                        pd.setIdProd(Convert.ToInt32(reader["ID_PRODUCTO"]));
                        pd.setDescProd(Convert.ToString(reader["DESCRIPCION"]));

                        lista.Add(pd);
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }

            }
            return lista;
        }

    }
}
