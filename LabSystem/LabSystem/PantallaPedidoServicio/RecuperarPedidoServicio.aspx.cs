using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static LabSystemPP3.Notificacion.Enum;

namespace LabSystemPP3.PantallaPedidoServicio
{
    public partial class RecuperarPedidoServicio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ConfirmacionDeOpciones();
            if (!IsPostBack)
            {
                lblIdCli.Text = "";
                UPPCli.Update();
                CargarClientes();
                CargarPedidos();
                Session["BusquedaEstadoServicio"] = false;
            }
        }

        private void CargarPedidos()
        {
            try
            {
                GrillaPedidos.DataSource = SqlPedido;
                GrillaPedidos.DataBind();
                UpdatePanel1.Update();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cargar los pedidos de servicio: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }
        private void CargarClientes()
        {
            try
            {
                GrillaClientes.DataSource = SqlCliente;
                GrillaClientes.DataBind();
                UpdatePanel3.Update();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrio un error al mostrar a los clientes: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        //metodo para mostrar alertas generales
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
                    RecuperarPedido();
                }
                Session["IdPedidoS"] = 0;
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
                UpdatePanel3.Update();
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
                UpdatePanel3.Update();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al buscar un cliente por su nombre: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            GrillaClientes.DataSource = null;
            GrillaClientes.DataSourceID = null;
            GrillaClientes.DataBind();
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
                UpdatePanel3.Update();
                CargarPedidos();

                UpdatePanel1.Update();
            }
        }

        protected void GrillaClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblIdCli.Text = GrillaClientes.DataKeys[GrillaClientes.SelectedIndex].Values["ID_CLIENTE"].ToString();
            lblNom.Text = GrillaClientes.Rows[GrillaClientes.SelectedIndex].Cells[2].Text;
            lblRs.Text = GrillaClientes.Rows[GrillaClientes.SelectedIndex].Cells[3].Text;
            UPPCli.Update();


            SqlPedidosDelCliente.SelectParameters["idCli"].DefaultValue = lblIdCli.Text;
            GrillaPedidos.DataSourceID = "SqlPedidosDelCliente";
            GrillaPedidos.AllowPaging = false;
            GrillaPedidos.DataBind();
            GrillaPedidos.AllowPaging = true;
            UpdatePanel1.Update();
        }

        //recuperar pedido

        private void RecuperarPedido()
        {
            try
            {
                string id = Session["IdPedidoS"].ToString();
                SqlPedido.DeleteParameters["idPed"].DefaultValue = id;
                SqlPedido.DeleteParameters["visible"].DefaultValue = "1";
                SqlPedido.Delete();

                SqlPedido.UpdateParameters["idPed"].DefaultValue = id;
                SqlPedido.UpdateParameters["idEstado"].DefaultValue = "6";
                SqlPedido.Update();
                GrillaPedidos.DataBind();
                UpdatePanel1.Update();
                string mensaje = "Se recupero el pedido de servicio con exito";
                MostrarAlerta(mensaje, NotificationType.success);
                CargarPedidos();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al recuperar el pedido: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }



        protected void GrillaPedidos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "Descripcion")
            {
                try
                {
                    string id = GrillaPedidos.DataKeys[index].Values["ID_PEDIDO"].ToString();
                    lblIdDesVer.Text = id;
                    tbDescVer.Text = GrillaPedidos.DataKeys[index].Values["DESCRIPCION"].ToString();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "mostrarModal", "mostrarModalDesc();", true);
                }
                catch (Exception ex)
                {
                    string msg = "Ocurrió un error al abrir la ventana Ver descripción: " + ex.Message;
                    MostrarAlerta(msg, NotificationType.error);
                }
            }

            if (e.CommandName == "Recuperar")
            {
                try
                {
                    string id = GrillaPedidos.DataKeys[index].Values["ID_PEDIDO"].ToString();

                    Session["IdPedidoS"] = id;
                    string mensaje = "¿Está seguro de querer recuperar el pedido " + id + "?";
                    AlertaRecuperar(mensaje, NotificationType.warning);
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al intentar recuperar el pedido: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
            if (e.CommandName == "Ver")
            {
                try
                {
                    string id = GrillaPedidos.DataKeys[index].Values["ID_PEDIDO"].ToString();
                    string eliminado = "e";
                    Response.Redirect($"~/PantallaPedidoServicio/VerServicioPendiente.aspx?id={id}&eliminado={eliminado}");
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al abrir la ventana de ver pedido: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }

            }
        }

        protected void GrillaClientes_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GrillaClientes.PageIndex = e.NewPageIndex;
            GrillaClientes.DataSource = null;
            GrillaClientes.DataSourceID = null;
            GrillaClientes.DataBind();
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

        protected void GrillaClientes_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

        }

        private void CargarPedidosPorEstado()
        {
            try
            {
                string tipo;
                if (RadioButton1.Checked) { tipo = "3"; }
                else { tipo = "4"; }
                SqlBuscarPorEstadoDePedidos.SelectParameters["Estado"].DefaultValue = "Cancelado";
                SqlBuscarPorEstadoDePedidos.SelectParameters["idTipo"].DefaultValue = tipo;
                GrillaPedidos.DataSourceID = null;
                GrillaPedidos.DataSource = SqlBuscarPorEstadoDePedidos;
                GrillaPedidos.DataBind();
                UpdatePanel1.Update();
                lblIdCli.Text = "";
                UPPCli.Update();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cargar el pedido de venta por su estado: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        private void CargarPedidoID()
        {
            try
            {
                SqlBuscarPedidoId.SelectParameters["IDPedido"].DefaultValue = tbBuscaPedido.Text;

                GrillaPedidos.DataSourceID = null;
                GrillaPedidos.DataSource = SqlBuscarPedidoId;
                GrillaPedidos.DataBind();
                UpdatePanel1.Update();
                Session["BusquedaEstadoServicio"] = false;
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cargar el pedido de venta por su codigo: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }

        }

        protected void GrillaPedidos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GrillaPedidos.PageIndex = e.NewPageIndex;
            if (lblIdCli.Text.Equals(""))
            {
                bool busquedaEsatdo = (bool)Session["BusquedaEstadoServicio"];
                if (busquedaEsatdo)
                {
                    CargarPedidosPorEstado();
                }
                else
                {
                    if (tbBuscaPedido.Text.Equals(""))
                    {
                        CargarPedidos();
                    }
                    else
                    {
                        CargarPedidoID();
                    }

                    UpdatePanel1.Update();
                }
            }
            else
            {
                try
                {
                    SqlPedidosDelCliente.SelectParameters["idCli"].DefaultValue =
                            this.GrillaClientes.DataKeys[GrillaClientes.SelectedIndex].Values["ID_CLIENTE"].ToString();
                    GrillaPedidos.DataSourceID = "SqlPedidosDelCliente";
                    GrillaPedidos.DataBind();
                    UpdatePanel1.Update();
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al cambiar de página en la tabla pedidos: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
        }

        protected void btnBuscarPedido_Click(object sender, EventArgs e)
        {
            if (tbBuscaPedido.Text.Equals(""))
            {
                GrillaPedidos.DataSource = null;
                GrillaPedidos.DataSourceID = null;
                GrillaPedidos.DataBind();
                CargarPedidos();
            }
            else
            {
                lblIdCli.Text = "";
                UPPCli.Update();
                CargarPedidoID();
            }
            Session["BusquedaEstadoServicio"] = false;
        }

        protected void btnCerrarDesc_Click(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "cerrarModal", "cerarDesc();", true);
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cerrar la ventana: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        protected void BtnLimp_Click(object sender, EventArgs e)
        {
            lblIdCli.Text = "";
            tbBuscaPedido.Text = "";
            UPPCli.Update();
            GrillaPedidos.DataSource = null;
            GrillaPedidos.DataSourceID = null;
            GrillaPedidos.DataBind();
            CargarPedidos();
            Session["BusquedaEstadoServicio"] = false;
        }

        protected void btnBuscarPorEstado_Click(object sender, EventArgs e)
        {
            CargarPedidosPorEstado();
            Session["BusquedaEstadoServicio"] = true;
        }
    }
}