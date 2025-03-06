using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class ProveedorDatos
    {
        public List<Proveedor> getAllProveedores()
        {
            List<Proveedor> lista = new List<Proveedor>();

            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(conString))
            {
                SqlCommand comando = new SqlCommand("selectProveedorALL", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                try
                {
                    conexion.Open();
                    SqlDataReader reader = comando.ExecuteReader();

                    while (reader.Read())
                    {
                        Proveedor prov = new Proveedor();
                        prov.setId(Convert.ToInt32(reader["ID_PROV"]));
                        prov.setnombre(Convert.ToString(reader["NOMBRE_PROV"]));
                        prov.setcuit((long)Convert.ToDecimal(reader["CUIT"]));
                        prov.setDesc(Convert.ToString(reader["DESCRIPCION"]));
                        lista.Add(prov);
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

        public List<Proveedor> getProveedores(string nom)
        {
            List<Proveedor> lista = new List<Proveedor>();

            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(conString))
            {
                SqlCommand comando = new SqlCommand("selectProveedor", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@nombre",nom);
                try
                {
                    conexion.Open();
                    SqlDataReader reader = comando.ExecuteReader();

                    while (reader.Read())
                    {
                        Proveedor prov = new Proveedor();
                        prov.setId(Convert.ToInt32(reader["ID_PROV"]));
                        prov.setnombre(Convert.ToString(reader["NOMBRE_PROV"]));
                        prov.setcuit((long)Convert.ToDecimal(reader["CUIT"]));
                        prov.setDesc(Convert.ToString(reader["DESCRIPCION"]));
                        lista.Add(prov);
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


        public int insertarProveedor(Proveedor prov)
        {
            int idProv = 0;
            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(conString))
            {
                SqlCommand comando = new SqlCommand("insertProveedor", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@cuit", prov.getcuit());
                comando.Parameters.AddWithValue("@descripcion", prov.getDesc());
                comando.Parameters.AddWithValue("@nombre", prov.getnombre());

                try
                {
                    conexion.Open();
                    idProv= Convert.ToInt32(comando.ExecuteScalar());
                    comando.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
            }
            return idProv;
        }

        public void proveedoreDelete(int id)
        {
            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;
            using (SqlConnection conexion = new SqlConnection(conString))
            {
                SqlCommand comando = new SqlCommand("deleteproveedor", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@id", id);


                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }

            }

        }

        public void proveedorUpdate(Proveedor pro)
        {
            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;
            using (SqlConnection conexion = new SqlConnection(conString))
            {
                SqlCommand comando = new SqlCommand("updateProveedor", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@id", pro.getId());
                comando.Parameters.AddWithValue("@cuit", pro.getcuit());
                comando.Parameters.AddWithValue("@nombre", pro.getnombre());
                comando.Parameters.AddWithValue("@descripcion", pro.getDesc());

                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }

                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
            }

        }
    }
}

