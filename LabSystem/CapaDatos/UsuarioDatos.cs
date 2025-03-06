using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class UsuarioDatos
    {

        public Usuario loginUsu(string nombre, string clave)
        {
            Usuario usu = new Usuario();

            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(conString))
            {
                SqlCommand comando = new SqlCommand("selectUsuarioPorNombreYContr", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@usuario", nombre);
                comando.Parameters.AddWithValue("@contrasenia", clave);
                comando.Parameters.AddWithValue("@FraseClave", "LabTecnoBuzón1209");
                try
                {
                    conexion.Open();
                    SqlDataReader reader = comando.ExecuteReader();

                    if (reader.Read())
                    {
                       
                        usu.id=(Convert.ToInt32(reader["ID_USUARIO"]));
                        usu.nombre=(Convert.ToString(reader["USUARIO"]));
                        usu.clave= (Convert.ToString(reader["CLAVE"]));
                        usu.idTipo= (Convert.ToInt32(reader["idTipoUsu"]));
                        usu.descTipo=(Convert.ToString(reader["descTipoUsu"]));
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }

            }
            return usu;
        }

        public int ModificarUsuario(string nombre, string clave, int id, int idTipo)
        {
            int resultado=0;

            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(conString))
            {
                SqlCommand comando = new SqlCommand("ModificarUsuario", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@usuario", nombre);
                comando.Parameters.AddWithValue("@clave", clave);
                comando.Parameters.AddWithValue("@idUsuario", id);
                comando.Parameters.AddWithValue("@idTipo", idTipo);
                comando.Parameters.AddWithValue("@fraseSecreta", "LabTecnoBuzón1209");
                try
                {
                    conexion.Open();
                    resultado = Convert.ToInt32(comando.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }

            }
            return resultado ;
        }
    }
}
