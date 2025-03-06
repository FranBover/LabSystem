using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class OrdenCompraDatos
    {
        public int insertarOrdenCompra(OrdendeCompra oc)
        {
            int idDetalle;
            OrdendeCompra orden = oc;
            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(conString))
            {


                SqlCommand comando = new SqlCommand("InsertOrdenDeCompra", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@idProv", orden.IdProv);
                comando.Parameters.AddWithValue("@fecha", orden.FechaOrdenCompra);
                comando.Parameters.AddWithValue("@total", orden.Total);
                comando.Parameters.AddWithValue("@delivery", orden.Delivery);
                comando.Parameters.AddWithValue("@iva", orden.iva);
                comando.Parameters.AddWithValue("@precioIva", orden.precioIva);
                comando.Parameters.AddWithValue("@autorizacion", orden.autorizacion);
                comando.Parameters.AddWithValue("@instruccion", orden.instrucciones);


                try
                {
                    conexion.Open();
                    idDetalle = Convert.ToInt32(comando.ExecuteScalar());
                    return idDetalle;
                }

                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
            }
        }


        public void insertarDireccionDeOC(DireccionOC direccion)
        {
            int idDetalle;
            DireccionOC direOC = direccion;
            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(conString))
            {


                SqlCommand comando = new SqlCommand("InsertDireccionesDeOrdenDeCompra", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;

                comando.Parameters.AddWithValue("@idOrdeCompra", direOC.idOc);
                comando.Parameters.AddWithValue("@telefono", direOC.telefono);
                comando.Parameters.AddWithValue("@direccion", direOC.direccion);
                comando.Parameters.AddWithValue("@provincia", direOC.provincia);
                comando.Parameters.AddWithValue("@ciudad", direOC.ciudad);
                comando.Parameters.AddWithValue("@codigoPostal", direOC.codPostal);
                comando.Parameters.AddWithValue("@tipo", direOC.tipo);


                try
                {
                    conexion.Open();
                    idDetalle = Convert.ToInt32(comando.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
            }
        }

        public int UpdateOrdenCompra(OrdendeCompra oc)
        {
            int idOc=0;
            OrdendeCompra orden = oc;
            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(conString))
            {


                SqlCommand comando = new SqlCommand("UpdateOrdenCompra", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@idOc", orden.idOrdCom);
                comando.Parameters.AddWithValue("@total", orden.Total);
                comando.Parameters.AddWithValue("@delivery", orden.Delivery);
                comando.Parameters.AddWithValue("@iva", orden.iva);
                comando.Parameters.AddWithValue("@precioIva", orden.precioIva);
                comando.Parameters.AddWithValue("@autorizacion", orden.autorizacion);
                comando.Parameters.AddWithValue("@instruccion", orden.instrucciones);


                try
                {
                    conexion.Open();
                    idOc = Convert.ToInt32(comando.ExecuteScalar());
                    
                }
                catch (Exception)
                {
                    throw;
                }
                conexion.Close();
            }
            return idOc;
        }

        public void insertarDetalleOrdenCompra(OrdenDeCompraDetalle oc)
        {
            OrdenDeCompraDetalle orden = oc;
            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(conString))
            {


                SqlCommand comando = new SqlCommand("InsertDetalleOrdenDeCompra", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@ID_ORD_COMP", orden.idOrdcom);
                comando.Parameters.AddWithValue("@ID_PROV", orden.idProv);
                comando.Parameters.AddWithValue("@IdProd", orden.idProd);
                comando.Parameters.AddWithValue("@CANTIDAD", orden.cantidad);
                comando.Parameters.AddWithValue("@PrecioUnitario", orden.precio);
                comando.Parameters.AddWithValue("@Total", orden.total);


                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                    conexion.Close();
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

    }
}
