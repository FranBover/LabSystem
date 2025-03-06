using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class CondicionIvaDatos
    {

        public List<CondicionIva> getCondIva()
        {
            List<CondicionIva> lista = new List<CondicionIva>();

            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(conString))
            {
                SqlCommand comando = new SqlCommand("seletCondicionIvaAll", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                try
                {
                    conexion.Open();
                    SqlDataReader reader = comando.ExecuteReader();

                    while (reader.Read())
                    {
                        CondicionIva iva = new CondicionIva();
                        iva.setidIva(Convert.ToInt32(reader["ID_CONDICION_IVA"]));
                        iva.setDesc(Convert.ToString(reader["DESC_COND_IVA"]));
                        lista.Add(iva);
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
