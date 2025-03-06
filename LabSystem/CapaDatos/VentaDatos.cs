using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class VentaDatos
    {
        public int insertarVenta(Ventas ven)
        {
            int idVen;
            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;
            
            using (SqlConnection conexion = new SqlConnection(conString))
            {
                SqlCommand comando = new SqlCommand("InsertVenta", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@ID_CLIENTE", ven.idCliente);
                comando.Parameters.AddWithValue("@ID_PEDIDO", ven.idped);
                comando.Parameters.AddWithValue("@FECHA_VENTA", ven.fechaVenta);
                comando.Parameters.AddWithValue("@Fecha_Pago", ven.fechaPago);
                comando.Parameters.AddWithValue("@id_estado_ven", ven.idEstadoven);
                comando.Parameters.AddWithValue("@total", ven.total);
                comando.Parameters.AddWithValue("@fechaConfirmPago", ven.fechaConfirmacion);
                comando.Parameters.AddWithValue("@idemp", ven.idEmp);
                comando.Parameters.AddWithValue("@instalacion", ven.instalacion);
                comando.Parameters.AddWithValue("@viatico", ven.viatico);
                comando.Parameters.AddWithValue("@IVA", ven.IVA);
                comando.Parameters.AddWithValue("@precioIVA ", ven.precioIVA);
                try
                {
                    conexion.Open();
                    idVen = Convert.ToInt32(comando.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    throw new ApplicationException("Ocurrió un error al insertar la venta.", ex);
                }
                return idVen;
            }

        }
    }
}
