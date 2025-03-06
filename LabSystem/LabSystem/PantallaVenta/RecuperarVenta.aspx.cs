using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static LabSystemPP3.Notificacion.Enum;

namespace LabSystemPP3.PantallaVenta
{
    public partial class RecuperarVenta : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ConfirmacionDeOpciones();
            //LblResOpe("");
            if (!IsPostBack)
            {
                CargarVentas();
                CargarClientes();
            }
        }

        private void CargarVentas()
        {
            try
            {
                GrillaVentas.DataSourceID = null;
                GrillaVentas.DataSource = SqlVentasTotales;
                GrillaVentas.DataBind();
                UpdatePanel1.Update();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cargar las ventas: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
            Session["idCliVenta"] = "0";

        }

        private void CargarClientes()
        {
            try
            {
                GrillaClientes.DataSourceID = null;
                GrillaClientes.DataSource = SqlCliente;
                GrillaClientes.DataBind();
                UpdatePanel2.Update();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cargar los clientes: " + ex.Message;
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



        //metodo para manejar la alerta de recuperar
        private void AlertaBorrar(string mensaje, NotificationType tipo)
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
            ScriptManager.RegisterStartupScript(this, this.GetType(), "confirmarAlerta", script, true);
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
                    RecuperarVentas();
                }
                Session["IDVen"] = 0;
                Session["Indice"] = 0;
            }
        }

        //recuperar venta

        private void RecuperarVentas()
        {
            try
            {
                int index = int.Parse(Session["Indice"].ToString());
                string idVenta = Session["IDVen"].ToString();
                string idPedido = GrillaVentas.DataKeys[index].Values["ID_PEDIDO"].ToString();
                SqlOperacionesV.DeleteParameters["idVenta"].DefaultValue = idVenta;
                SqlOperacionesV.DeleteParameters["visible"].DefaultValue = "1";
                SqlOperacionesV.Delete();
                SqlOperacionesV.UpdateParameters["idVenta"].DefaultValue = idVenta;
                SqlOperacionesV.UpdateParameters["idEstado"].DefaultValue = "1";
                SqlOperacionesV.Update();
                SqlPedidosDelCliente.DeleteParameters["idPed"].DefaultValue = idPedido;
                SqlPedidosDelCliente.DeleteParameters["visible"].DefaultValue = "1";
                SqlPedidosDelCliente.Delete();
                SqlPedidosDelCliente.UpdateParameters["idPed"].DefaultValue=idPedido;
                SqlPedidosDelCliente.UpdateParameters["idEstado"].DefaultValue = "4";
                SqlPedidosDelCliente.Update();
                CargarVentas();
                UpdatePanel1.Update();
                string mensaje = "Se recupero la venta con exito";
                MostrarAlerta(mensaje, NotificationType.success);
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al intentar recuperar la venta: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }


        protected void GrillaVentas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            string idVenta = "";
            if (e.CommandName == "Recuperar")
            {
                idVenta = GrillaVentas.DataKeys[index].Values["ID_VENTA"].ToString();
            }

             if (e.CommandName == "Recuperar")
            {
                    Session["IDVen"] = idVenta;
                    Session["Indice"] = index;
                    string mensaje = "¿Está seguro de querer recuperar la venta?";
                    AlertaBorrar(mensaje, NotificationType.warning);
            }
        }

        private void BuscarClienteNombre()
        {
            try
            {
                // Cambiar el parámetro de búsqueda antes de enlazar la nueva fuente de datos
                SqlBuscarCliente.SelectParameters["Nombre"].DefaultValue = txtBuscar.Text;

                // Desvincular cualquier DataSource previamente asignado
                GrillaClientes.DataSourceID = null;
                GrillaClientes.DataSource = SqlBuscarCliente;  // Asignar directamente el SqlDataSource
                GrillaClientes.DataBind();  // Enlazar los datos
                UpdatePanel2.Update();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al buscar un cliente por su nombre: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        private void BuscarClienteRazonsocial()
        {
            try
            {
                // Cambiar el parámetro de búsqueda antes de enlazar la nueva fuente de datos
                SqlBuscarCliRazonSocial.SelectParameters["Rs"].DefaultValue = txtBuscar.Text;

                // Desvincular cualquier DataSource previamente asignado
                GrillaClientes.DataSourceID = null;
                GrillaClientes.DataSource = SqlBuscarCliRazonSocial;  // Asignar directamente el SqlDataSource
                GrillaClientes.DataBind();  // Enlazar los datos
                UpdatePanel2.Update();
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
                Session["idCliVenta"] = "0";
                CargarVentas();
                CargarClientes();
                UpdatePanel2.Update();
            }
        }
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            BuscarCliente();
        }


        protected void GrillaClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                lblId.Text = this.GrillaClientes.DataKeys[GrillaClientes.SelectedIndex].Values["ID_CLIENTE"].ToString();
                Session["idCliVenta"] = this.GrillaClientes.DataKeys[GrillaClientes.SelectedIndex].Values["ID_CLIENTE"].ToString();

                SqlVentas.SelectParameters["idCli"].DefaultValue = this.GrillaClientes.DataKeys[GrillaClientes.SelectedIndex].Values["ID_CLIENTE"].ToString();

                GrillaVentas.DataSourceID = "SqlVentas";
                GrillaVentas.AllowPaging = false;
                GrillaVentas.DataBind();
                GrillaVentas.AllowPaging = true;
                UpdatePanel1.Update();
            }
            catch (Exception ex) { throw; }

        }


        protected void GrillaVentas_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GrillaVentas.PageIndex = e.NewPageIndex;
            if (lblId.Text.Equals(""))
            {
                if (tbBuscaPedido.Text.Equals(""))
                {
                    CargarVentas();
                }
                else
                {
                    if (RbBuscIdVenta.Checked)
                    {
                        CargarVentasID();
                    }
                    else { CargarVentasIDPedido(); }
                }

                UpdatePanel1.Update();
            }
            else
            {
                try
                {
                    SqlVentas.SelectParameters["idCli"].DefaultValue = this.GrillaClientes.DataKeys[GrillaClientes.SelectedIndex].Values["ID_CLIENTE"].ToString();

                    GrillaVentas.DataSourceID = "SqlVentas";
                    GrillaVentas.AllowPaging = false;
                    GrillaVentas.DataBind();
                    GrillaVentas.AllowPaging = true;
                    UpdatePanel1.Update();
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al cambiar de página en la tabla pedidos: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
        }

        protected void GrillaClientes_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GrillaClientes.PageIndex = e.NewPageIndex;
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


        private void CargarVentasID()
        {
            try
            {
                SqlVentasId.SelectParameters["idVen"].DefaultValue = tbBuscaPedido.Text;

                GrillaVentas.DataSourceID = null;
                GrillaVentas.DataSource = SqlVentasId;
                GrillaVentas.DataBind();
                UpdatePanel1.Update();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cargar la venta por su id: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        private void CargarVentasIDPedido()
        {
            try
            {
                SqlPedidosDelCliente.SelectParameters["Idped"].DefaultValue = tbBuscaPedido.Text;

                GrillaVentas.DataSourceID = null;
                GrillaVentas.DataSource = SqlPedidosDelCliente;
                GrillaVentas.DataBind();
                UpdatePanel1.Update();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cargar la venta por su pedido: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        protected void btnBuscarPedido_Click(object sender, EventArgs e)
        {
            GrillaVentas.DataSource = null;
            GrillaVentas.DataSourceID = null;
            GrillaVentas.DataBind();
            if (tbBuscaPedido.Text.Equals(""))
            {
                CargarVentas();
            }
            else
            {
                lblId.Text = "";
                if (RbBuscIdVenta.Checked)
                {
                    CargarVentasID();
                }
                else { CargarVentasIDPedido(); }


            }
        }

        protected void btnCerrarDudas_Click(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "cerrarModal", "cerarDeudas();", true);
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cerrar la ventana: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

    }
}