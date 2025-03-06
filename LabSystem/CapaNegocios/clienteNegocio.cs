using CapaDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocios
{
    public class clienteNegocio
    {
        public List<Cliente> listarClientes() {
            clienteDatos cliente= new clienteDatos();
            List<Cliente>clientes = cliente.getAllClientes();
            return clientes;
        }

        public List<Cliente> buscarClientes(string nombre)
        {
            clienteDatos cliente = new clienteDatos();
            List<Cliente> clientes = cliente.getClientes(nombre);
            return clientes;
        }
        public int insertar(Cliente cli) { 
        clienteDatos clienteDatos = new clienteDatos();
         return clienteDatos.insertarCliente(cli);
        }

        public void ClienteDelete(int id) 
        {
            clienteDatos clienteDatos = new clienteDatos();
            clienteDatos.clientesDeletel(id);
        }

        public void ClienteUpdate(Cliente cli)
        {
            clienteDatos clienteDatos = new clienteDatos();
            clienteDatos.clientesUpdate(cli);
        }
    }
}
