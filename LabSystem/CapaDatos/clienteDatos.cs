using CapaEntidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class clienteDatos
    {
        public List<Cliente> getAllClientes()
        {
            List<Cliente> lista = new List<Cliente>();

            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(conString))
            {
                SqlCommand comando = new SqlCommand("selectClienteALL", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                try
                {
                    conexion.Open();
                    SqlDataReader reader = comando.ExecuteReader();

                    while (reader.Read())
                    {
                        Cliente cli = new Cliente();
                        cli.setId(Convert.ToInt32(reader["ID_CLIENTE"]));
                        cli.setnombre(Convert.ToString(reader["NOM_CLIENTE"]));
                        cli.setcuit((long)Convert.ToDecimal(reader["CUIT_CLIENTE"]));
                        cli.setidIva(Convert.ToInt32(reader["ID_CONDICION_IVA"]));
                        cli.setDescIva(Convert.ToString(reader["DESC_COND_IVA"]));
                        if (reader["RAZON_SOCIAL"].GetType() != typeof(DBNull))
                        {
                            cli.setrazonSocial(Convert.ToString(reader["RAZON_SOCIAL"]));
                        }
                        else { cli.setrazonSocial(""); }
                        cli.setprivPubid(Convert.ToInt32(reader["priv_pub"]));
                        lista.Add(cli);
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

        public List<Cliente> getClientes(string nombre)
        {
            List<Cliente> lista = new List<Cliente>();

            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(conString))
            {
                SqlCommand comando = new SqlCommand("selectCliente", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@Nombre",nombre);
                try
                {
                    conexion.Open();
                    SqlDataReader reader = comando.ExecuteReader();

                    while (reader.Read())
                    {
                        Cliente cli = new Cliente();
                        cli.setId(Convert.ToInt32(reader["ID_CLIENTE"]));
                        cli.setnombre(Convert.ToString(reader["NOM_CLIENTE"]));
                        cli.setcuit((long)Convert.ToDecimal(reader["CUIT_CLIENTE"]));
                        cli.setidIva(Convert.ToInt32(reader["ID_CONDICION_IVA"]));
                        cli.setDescIva(Convert.ToString(reader["DESC_COND_IVA"]));
                        if (reader["RAZON_SOCIAL"].GetType() != typeof(DBNull))
                        {
                            cli.setrazonSocial(Convert.ToString(reader["RAZON_SOCIAL"]));
                        }
                        else { cli.setrazonSocial(""); }
                        cli.setprivPubid(Convert.ToInt32(reader["priv_pub"]));
                        lista.Add(cli);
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
        public int insertarCliente(Cliente cli)
        {
            int idCliente = 0;
            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(conString))
            {
                SqlCommand comando = new SqlCommand("ClientesInsert", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@idIva", cli.getIdIva());
                comando.Parameters.AddWithValue("@cuitCliente", cli.getcuit());
                comando.Parameters.AddWithValue("@razonSocial", cli.getrazonSociak());
                comando.Parameters.AddWithValue("@nombre", cli.getnombre());
                comando.Parameters.AddWithValue("@priv_pub", cli.getprivPuba());

                try
                {
                    conexion.Open();
                    idCliente= Convert.ToInt32(comando.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
                return idCliente;
            }

        }

        public void clientesDeletel(int id)
        {
            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;
            using (SqlConnection conexion = new SqlConnection(conString))
            {
                SqlCommand comando = new SqlCommand("deleteCliente", conexion);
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

        public void clientesUpdate(Cliente cli)
        {
            string conString = System.Configuration.ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;
            using (SqlConnection conexion = new SqlConnection(conString))
            {
                SqlCommand comando = new SqlCommand("updateClientes", conexion);
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@id", cli.getId());
                comando.Parameters.AddWithValue("@idIva", cli.getIdIva());
                comando.Parameters.AddWithValue("@cuitCliente", cli.getcuit());
                comando.Parameters.AddWithValue("@razonSocial", cli.getrazonSociak());
                comando.Parameters.AddWithValue("@nombre", cli.getnombre());
                comando.Parameters.AddWithValue("@ambito", cli.getprivPuba());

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
