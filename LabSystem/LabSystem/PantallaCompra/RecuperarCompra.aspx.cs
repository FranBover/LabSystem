using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static LabSystemPP3.Notificacion.Enum;

namespace LabSystemPP3.PantallaCompra
{
    public partial class RecuperarCompra : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ConfirmacionDeOpciones();
            if (!IsPostBack)
            {
                CargarCompras();
            }
        }

        private void CargarCompras()
        {
            try
            {
                Grilla.DataSource = SqlCompra;
                Grilla.DataBind();
                UpdatePanel1.Update();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cargar las compras " + ex.Message;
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
                confirmButtonColor: '#305d6',  // Color del botón de confirmar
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
                    RecuperarPedidoCom();
                }
                Session["IndiceCompra"] = 0;
            }
        }


        //borrar pedido

        private void RecuperarPedidoCom()
        {
            try
            {
                int indice = int.Parse(Session["IndiceCompra"].ToString());

                SqlCompra.DeleteParameters["idCompra"].DefaultValue = Grilla.DataKeys[indice].Values["ID_COMPRA"].ToString();
                SqlCompra.DeleteParameters["visible"].DefaultValue = "1";
                SqlCompra.Delete();

                SqlCompra.UpdateParameters["idCompra"].DefaultValue = Grilla.DataKeys[indice].Values["ID_COMPRA"].ToString();
                SqlCompra.UpdateParameters["estado"].DefaultValue = "1";
                SqlCompra.Update();

                UpdatePanel1.Update();
                Response.Redirect("~/PantallaCompra/RecuperarCompra.aspx");
                string mensaje = "Se recupero lacompra con exito";
                MostrarAlerta(mensaje, NotificationType.success);
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al borrar la compra: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }


        protected void Grilla_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "Recuperar")
            {
                int id = int.Parse(this.Grilla.DataKeys[index].Values["ID_ORD_COMP"].ToString());
                try
                {

                    Session["IndiceCompra"] = index;
                    string mensaje = "¿Está seguro de querer recuperar la orden de compra " + id + "?";
                    AlertaRecuperar(mensaje, NotificationType.warning);

                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al recuperar la orden de compra " + id + " " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
            if (e.CommandName == "Ver")
            {
                int id = int.Parse(this.Grilla.DataKeys[index].Values["ID_ORD_COMP"].ToString());
                try
                {

                    Response.Redirect($"~/PantallaOrdendecompra/paginaOrdenCompra.aspx?Id={id}");
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al ver la orden de compra " + id + " " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
        }

        protected void Grilla_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                Grilla.PageIndex = e.NewPageIndex;
                if (txtBuscar.Text.Equals(""))
                {
                    CargarCompras();
                }
                else { CargarComprasId(); }

            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cambiar la página de la tabla compras: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }


        private void CargarComprasId()
        {
            try
            {
                // Cambiar el parámetro de búsqueda antes de enlazar la nueva fuente de datos
                string ID = txtBuscar.Text;
                SqlBuscarCompraId.SelectParameters["idOrdcom"].DefaultValue = ID;

                // Desvincular cualquier DataSource previamente asignado
                Grilla.DataSourceID = null;
                Grilla.DataSource = SqlBuscarCompraId;  // Asignar directamente el SqlDataSource
                Grilla.DataBind();  // Enlazar los datos
                UpdatePanel1.Update();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cargar las compras " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            Grilla.DataSource = null;
            Grilla.DataSourceID = null;
            Grilla.DataBind();
            if (txtBuscar.Text.Equals(""))
            {
                CargarCompras();
            }
            else
            {

                CargarComprasId();

            }
        }
    }
}