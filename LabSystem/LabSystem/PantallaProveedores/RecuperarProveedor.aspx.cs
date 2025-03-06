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

namespace LabSystemPP3.PantallaProveedores
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ConfirmacionDeOpciones();

            if (!IsPostBack)
            {
                CargarProveedores();
            }
        }

        private void CargarProveedores()
        {
            try
            {
                Grilla.DataSourceID = null;
                Grilla.DataSource = SqlDataSource1;
                Grilla.DataBind();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cargar los proveedores: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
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
                    RecuperarProveedor();
                    Session["idProv"] = "0";
                }
                else { Session["idProv"] = "0"; }
            }
        }





        protected void Grilla_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            if (e.CommandName == "Recuperar")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                Session["idProv"] = Grilla.DataKeys[index].Values["ID_PROV"].ToString();
                string mensaje = "¿Seguro que desea recuperar al proveedor?";
                AlertaRecuperar(mensaje, NotificationType.warning);
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtBuscar.Text.Equals(""))
            {
                try
                {
                    // Desvincular cualquier DataSource previamente asignado
                    Grilla.DataSourceID = null;
                    Grilla.DataSource = SqlDataSource1;  // Asignar directamente el SqlDataSource
                    Grilla.DataBind();  // Enlazar los datos
                    UpdatePanel1.Update();
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al buscar a los proveedores: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
            else
            {
                try
                {
                    // Cambiar el parámetro de búsqueda antes de enlazar la nueva fuente de datos
                    SqlDataSource2.SelectParameters["Nombre"].DefaultValue = txtBuscar.Text;

                    // Desvincular cualquier DataSource previamente asignado
                    Grilla.DataSourceID = null;
                    Grilla.DataSource = SqlDataSource2;  // Asignar directamente el SqlDataSource
                    Grilla.DataBind();  // Enlazar los datos
                    UpdatePanel1.Update();
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al buscar a los proveedores: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);

                }
            }
        }


        protected void Grilla_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            Grilla.PageIndex = e.NewPageIndex;
            if (txtBuscar.Text.Equals(""))
            {
                try
                {
                    Grilla.DataSource = SqlDataSource1;
                    Grilla.DataBind();
                    UpdatePanel1.Update();
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al cambiar de página la tabla proveedores: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
            else
            {
                try
                {
                    SqlDataSource2.SelectParameters["Nombre"].DefaultValue = txtBuscar.Text;
                    Grilla.DataSource = SqlDataSource2;
                    Grilla.DataBind();
                    UpdatePanel1.Update();
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al cambiar de página la tabla proveedores: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
        }

        private void RecuperarProveedor()
        {
            try
            {
                SqlDataSource1.DeleteParameters["id"].DefaultValue = Session["idProv"].ToString();
                SqlDataSource1.DeleteParameters["visible"].DefaultValue = "1";
                SqlDataSource1.Delete();
                Grilla.DataSourceID = null;
                Grilla.DataSource = SqlDataSource1;
                Grilla.DataBind();
                UpdatePanel1.Update();
                MostrarAlerta("Se recupero al proveedor con éxito", NotificationType.success);
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al recuperar al proveedores: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }
    }
}