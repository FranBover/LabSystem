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

namespace LabSystemPP3.PantallaCliente
{
    public partial class RecuperarClientes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ConfirmacionDeOpciones();
            if (!IsPostBack)
            {
                CargarClientes();
            }
        }

        private void CargarClientes()
        {
            try
            {
                Grilla.DataSource = SqlDataSource1;
                Grilla.DataBind();
            }
            catch (Exception ex)
            {
                string msg = "Ocurrió un error al cargar los clientes: " + ex.Message;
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

        protected void Grilla_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Recuperar")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                Session["IdCliente"] = Grilla.DataKeys[index].Values["ID_CLIENTE"].ToString();
                string mensaje = "¿Seguro que desea recuperar al cliente?";
                AlertaRecuperar(mensaje,NotificationType.warning);
            }
        }

        //metodo para manejar la alerta de borrado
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
                    RecuperarCliente();
                    Session["IdCliente"] = "0";
                }
                else { Session["IdCliente"] = "0"; }
            }
        }

        private void RecuperarCliente()//este lo puedo usar
        {
            try
            {
                SqlDataSource1.DeleteParameters["id"].DefaultValue = Session["IdCliente"].ToString();
                SqlDataSource1.DeleteParameters["visible"].DefaultValue = "1";
                SqlDataSource1.Delete();
                Grilla.DataSourceID = null;
                Grilla.DataSource = SqlDataSource1;
                Grilla.DataBind();
                UpdatePanel1.Update();
                string mensaje = "Se recupero al cliente con exito";
                MostrarAlerta(mensaje, NotificationType.success);
            }
            catch (Exception ex)
            {
                string msg = "Ocurrió un error al recuperar el cliente: " + ex.Message;
                MostrarAlerta(msg, NotificationType.error);
            }
        }

        private void BuscarClienteRazonsocial()
        {
            try
            {
                // Cambiar el parámetro de búsqueda antes de enlazar la nueva fuente de datos
                SqlBuscarCliRazonSocial.SelectParameters["Rs"].DefaultValue = txtBuscar.Text;

                // Desvincular cualquier DataSource previamente asignado
                Grilla.DataSourceID = null;
                Grilla.DataSource = SqlBuscarCliRazonSocial;  // Asignar directamente el SqlDataSource
                Grilla.DataBind();  // Enlazar los datos
                UpdatePanel1.Update();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al buscar un cliente por su nombre: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        private void BuscarClienteNombre()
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
                string mensaje = "Ocurrió un error al buscar un cliente por su nombre: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        private void BuscarCliente()
        {
            if (!txtBuscar.Text.Equals(""))
            {
                try
                {
                    if (RbBuscNom.Checked)
                    {
                        BuscarClienteNombre();
                    }
                    else
                    {
                        BuscarClienteRazonsocial();
                    }
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al buscar un cliente: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
            else 
            { 
                CargarClientes();
                UpdatePanel1.Update();
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            BuscarCliente();
        }

        protected void Grilla_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            Grilla.PageIndex = e.NewPageIndex;
            if (txtBuscar.Text.Equals(""))
            {
                CargarClientes();
            }
            else
            {

                try
                {
                    if (RbBuscNom.Checked)
                    {
                        BuscarClienteNombre();
                    }
                    else
                    {
                        BuscarClienteRazonsocial();
                    }
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al buscar un cliente: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
        }


        protected void SqlDataSource1_Deleted(object sender, SqlDataSourceStatusEventArgs e)
        {
            if (e.Exception == null)
            {
                string mensaje = "El cliente se recupero correctamente";
                MostrarAlerta(mensaje, NotificationType.success);
            }
            else
            {
                MostrarAlerta("Ocurrió un error al recuperar el cliente", NotificationType.error);
            }
        }
    }
}