using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class ClaveDatos
    {
        private SqlConnection _conexion;

        public ClaveDatos()
        {
            string conString = ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;
            _conexion = new SqlConnection(conString);
        }

        public void AbrirClave()
        {
            if (_conexion.State == ConnectionState.Closed)
            {
                _conexion.Open();
            }

            using (SqlCommand cmd = new SqlCommand("OPEN SYMMETRIC KEY ClaveSimetrica DECRYPTION BY PASSWORD = 'LabTecnoBuzón1209';", _conexion))
            {
                cmd.ExecuteNonQuery();
            }
        }

        public void CerrarClave()
        {
            if (_conexion.State != ConnectionState.Closed)
            {
                using (SqlCommand cmd = new SqlCommand("CLOSE SYMMETRIC KEY ClaveSimetrica;", _conexion))
                {
                    cmd.ExecuteNonQuery();
                }
                _conexion.Close();
            }
        }
    }

}
