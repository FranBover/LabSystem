using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static LabSystemPP3.Notificacion.Enum;

namespace LabSystemPP3.PantallaUsuarios
{
    public partial class RecuperarUsuario : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ConfirmacionDeOpciones();
            if (!IsPostBack)
            {
                CargarUsuario();
                Session["BusquedaTipo"] = false;
            }

        }

        private void CargarUsuario()
        {
            try
            {
                GrillaUsuarios.DataSource = SqlUsuarios;
                GrillaUsuarios.DataBind();
                UpdatePanel1.Update();
                Session["BusquedaTipo"] = false;
            }
            catch (Exception ex)
            {
                string msg = "Ocurrió un error al cargar los usuarios: " + ex.Message;
                MostrarAlerta(msg, NotificationType.error);
            }
        }


        //metod para mostrar alertas generales
        private void MostrarAlerta(string mensaje, NotificationType tipo)
        {
            string script = $@"
                Swal.fire({{
                title: '{mensaje}',
                icon: '{tipo.ToString().ToLower()}',
                confirmButtonText: 'OK',
                confirmButtonColor: '#28a745'
                }});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "mostrarAlerta", script, true);
        }

        //metodo para manejar la alerta de borrar
        private void AlertaRecuperar(string mensaje, NotificationType tipo)
        {

            string script = $@"
                Swal.fire({{
                title: '{mensaje}',
                icon: '{tipo.ToString().ToLower()}',
                showDenyButton: true,
                confirmButtonText: 'Recuperar',
                denyButtonText: `Cancelar`,
                confirmButtonColor: '#3085d6',  // Color del botón de confirmar
                denyButtonColor: '#d33'         // Color del botón de negar (Deny)
                }}).then((result) => {{
                if (result.isConfirmed) {{
                    __doPostBack('UpdatePanel1', 'Recuperar'); // Enviar al servidor
                }} else if (result.isDenied) {{
                }}
                }});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "borrarAlerta", script, true);
        }

        //metodo para confirmar el borrado
        private void ConfirmacionDeOpciones()
        {
            string target = Request.Form["__EVENTTARGET"];
            string argument = Request.Form["__EVENTARGUMENT"];

            if (target == "UpdatePanel1") // Asegúrate de que coincida con el UpdatePanel
            {
                if (argument == "Recuperar")
                {
                    RecuperarUsuarios();
                    Session["IdUsuRecuperar"] = "0";
                }
                else { Session["IdUsuRecuperar"] = "0"; }
            }
        }

        protected void GrillaUsuarios_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Recuperar")
            {
                try
                {

                    int index = Convert.ToInt32(e.CommandArgument);
                    Session["IdUsuRecuperar"] = GrillaUsuarios.DataKeys[index].Values["ID_USUARIO"].ToString();
                    string mensaje = "¿Seguro que desea recuperar al usuario?";
                    AlertaRecuperar(mensaje, NotificationType.warning);

                }
                catch (Exception ex)
                {
                    string msg = "Ocurrió un error al abrir la ventana modificar empleado: " + ex.Message;
                    MostrarAlerta(msg, NotificationType.error);
                }
            }
        }

        protected void GrillaUsuarios_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GrillaUsuarios.PageIndex = e.NewPageIndex;
            bool busquedaEsatdo = (bool)Session["BusquedaTipo"];
            if (busquedaEsatdo)
            {
                BuscarPorTipo();
            }
            else
            {
                if (tbBuscaNom.Text.Equals(""))
                {
                    CargarUsuario();
                }
                else
                {
                    BuscarPorNombre();
                }

                UpdatePanel1.Update();
            }
        }

        private void RecuperarUsuarios()
        {
            try
            {

                string idUsu = Session["IdUsuRecuperar"].ToString();
                SqlUsuarios.DeleteParameters["idUsuario"].DefaultValue = idUsu;
                SqlUsuarios.DeleteParameters["visible"].DefaultValue = "1";
                SqlUsuarios.Delete();
                CargarUsuario();
                string mensaje = "Se recupero al usuario con exito";
                MostrarAlerta(mensaje, NotificationType.success);
            }
            catch (Exception ex)
            {

                string mensaje = "Ocurrió un recuperar al eliminar el usuario: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }

        }


        private void BuscarPorTipo()
        {
            try
            {
                SqlBuscarUsuarioTipo.SelectParameters["idTipo"].DefaultValue = DropDownList1.SelectedValue;
                GrillaUsuarios.DataSource = SqlBuscarUsuarioTipo;
                GrillaUsuarios.DataBind();
                UpdatePanel1.Update();
                Session["BusquedaTipo"] = true;
            }
            catch (Exception ex)
            {
                string msg = "Ocurrió un error al cargar los usuarios por su tipo: " + ex.Message;
                MostrarAlerta(msg, NotificationType.error);
            }
        }

        protected void btnBuscarPorTipo_Click(object sender, EventArgs e)
        {
            BuscarPorTipo();
            Session["BusquedaTipo"] = true;
        }

        private void BuscarPorNombre()
        {
            try
            {
                SqlBuscarUsuario.SelectParameters["Nombre"].DefaultValue = tbBuscaNom.Text;
                GrillaUsuarios.DataSource = SqlBuscarUsuario;
                GrillaUsuarios.DataBind();
                UpdatePanel1.Update();
            }
            catch (Exception ex)
            {
                string msg = "Ocurrió un error al cargar los usuarios por su nombre: " + ex.Message;
                MostrarAlerta(msg, NotificationType.error);
            }
            Session["BusquedaTipo"] = false;
        }

        protected void btnBuscarNom_Click(object sender, EventArgs e)
        {
            if (tbBuscaNom.Text.Equals(""))
            {
                CargarUsuario();
                Session["BusquedaTipo"] = false;
            }
            else
            {
                BuscarPorNombre();
                Session["BusquedaTipo"] = false;
            }
        }

        protected void BtnLimp_Click(object sender, EventArgs e)
        {
            CargarUsuario();
            Session["BusquedaTipo"] = false;
        }
    }
}