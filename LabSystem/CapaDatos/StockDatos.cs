using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class StockDatos
    {
        public int VerificarStock(int idProd, int cantPed)
        {

            int resultado = 0;

            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(conString))
            {
                using (SqlCommand cmd = new SqlCommand("VerificarStock", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@idProd", idProd);
                    cmd.Parameters.AddWithValue("@cantPed", cantPed);


                    SqlParameter resultadoParam = new SqlParameter("@resultado", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(resultadoParam);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    resultado = (int)resultadoParam.Value;
                }
            }

            return resultado;
        }
    }
}
