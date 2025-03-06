using CapaEntidades;
using CapaNegocios;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static LabSystemPP3.Notificacion.Enum;

namespace LabSystemPP3.PantallaEmpleados
{
    public partial class RecuperarEmpleados : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ConfirmacionDeOpciones();
            if (!IsPostBack)
            {
                CargarEmpleado();
            }
        }


        private void CargarEmpleado()
        {
            try
            {
                GrillaEmpleado.DataSource = SqlEmpleado;
                GrillaEmpleado.DataBind();
                UpdatePanel1.Update();
            }
            catch (Exception ex)
            {
                string msg = "Ocurrió un error al cargar los empleados: " + ex.Message;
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
                    RecuperarEmpleado();
                    Session["IdEmpleado"] = "0";
                }
                else { Session["IdEmpleado"] = "0"; }
            }
        }

        private void busquedaEmpleado()
        {
            try
            {
                SqlBuscarEmpleado.SelectParameters["nom"].DefaultValue = txtBuscar.Text;
                GrillaEmpleado.DataSource = SqlBuscarEmpleado;
                GrillaEmpleado.DataBind();
                UpdatePanel1.Update();
            }
            catch (Exception ex)
            {
                CargarEmpleado();
                string msg = "Ocurrió un error al buscar el empleado " + ex.Message;
                MostrarAlerta(msg, NotificationType.error);
            }

        }
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtBuscar.Text.Equals(""))
            {
                CargarEmpleado();
            }
            else { busquedaEmpleado(); }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {

        }

        protected void GrillaEmpleado_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GrillaEmpleado.PageIndex = e.NewPageIndex;
            if (txtBuscar.Text.Equals(""))
            {
                CargarEmpleado();
            }
            else { busquedaEmpleado(); }
        }

        protected void GrillaEmpleado_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Recuperar")
            {
                try
                {
                    int index = Convert.ToInt32(e.CommandArgument);
                    Session["IdEmpleado"]= GrillaEmpleado.DataKeys[index].Values["ID_EMPLEADO_SERVICIO"].ToString();
                    string mensaje = "¿Está seguro de querer recuperar al empleado?";
                    AlertaRecuperar(mensaje, NotificationType.warning);
                }
                catch (Exception ex)
                {
                    string msg = "Ocurrió un error al abrir la ventana Ver areas: " + ex.Message;
                    MostrarAlerta(msg, NotificationType.error);
                }
            }

             if (e.CommandName == "Areas")
            {
                try
                {
                    int index = Convert.ToInt32(e.CommandArgument);
                    SqlAreas.SelectParameters["idEmp"].DefaultValue = GrillaEmpleado.DataKeys[index].Values["ID_EMPLEADO_SERVICIO"].ToString();
                    GridViewAreas.DataSource = SqlAreas;
                    GridViewAreas.DataBind();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "mostrarModal", "mostrarModalAreas();", true);
                }
                catch (Exception ex)
                {
                    string msg = "Ocurrió un error al abrir la ventana Ver areas: " + ex.Message;
                    MostrarAlerta(msg, NotificationType.error);
                }
            }
        }

        //
        private void RecuperarEmpleado()
        {
            try
            {

                string idEmpleado = Session["IdEmpleado"].ToString();
                SqlEmpleado.DeleteParameters["idEmpleado"].DefaultValue = idEmpleado;
                SqlEmpleado.DeleteParameters["visible"].DefaultValue = "1";
                SqlEmpleado.Delete();
                string mensaje = "Se recupero al empleado con exito";
                MostrarAlerta(mensaje, NotificationType.success);
                CargarEmpleado();
            }
            catch (Exception ex)
            {

                string mensaje = "Ocurrió un error al recuperar el empleado: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }

        }


        protected void btnCerrarAreas_Click(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "cerrarModal", "cerarAreas();", true);
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cerrar la ventana: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }
    }
}