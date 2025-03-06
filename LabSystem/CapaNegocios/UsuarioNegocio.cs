using CapaDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocios
{
    public class UsuarioNegocio
    {
        public Usuario Login(string nombre, string clave)
        {
            UsuarioDatos ud = new UsuarioDatos();
            return ud.loginUsu(nombre, clave);
        }

        public int ModificarUsu(string nombre, string clave,int id,int idTipo) 
        {
            UsuarioDatos ud = new UsuarioDatos();
            return ud.ModificarUsuario(nombre, clave,id, idTipo);
        }
    }
}
