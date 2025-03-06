using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class EmpleadoDatos
    {
        public int insertarEmpleado(Empleado emp)
        {
            int idEmp = 0;
            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(conString))
            {
                SqlCommand comando = new SqlCommand("InsertEmpleado", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@dni", emp.dni);
                comando.Parameters.AddWithValue("@nombre", emp.nombre);
                comando.Parameters.AddWithValue("@apellido", emp.apellido);
                if (emp.telefono == -1)
                {
                    comando.Parameters.AddWithValue("@telefono", null);
                }
                else
                {
                    comando.Parameters.AddWithValue("@telefono", emp.telefono);
                }
                comando.Parameters.AddWithValue("@email", emp.email);

                try
                {
                    conexion.Open();
                    idEmp = Convert.ToInt32(comando.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
                return idEmp;
            }

        }
    }
}
