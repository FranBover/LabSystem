using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.EnterpriseServices;
using System.Linq;
using System.Net.Sockets;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static LabSystemPP3.Notificacion.Enum;

namespace LabSystemPP3.PantallaPedidoServivio
{
    public partial class ListadoPedidoServicios : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ConfirmacionDeOpciones();
            if (!IsPostBack)
            {
                VerBotonRecupProducto();
                lblIdCli.Text = "";
                UPPCli.Update();
                CargarClientes();
                CargarPedidos();
                Session["ClienSeleccionado"] = false;
                Session["BusquedaEstadoServicio"] = false;
            }
        }

        private void VerBotonRecupProducto()
        {
            if (Session["NombreUsuario"] != null)
            {
                int idTipo = int.Parse(Session["IdTipoUsuario"].ToString());
                if (idTipo == 1)
                {
                    btnRecupPedidos.Enabled = true;
                    btnRecupPedidos.Visible = true;
                }
            }
            else { Response.Redirect("~/Login/Login.aspx"); }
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
                MostrarAlerta(mensaje,NotificationType.error);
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
        private void AlertaBorrar(string mensaje, NotificationType tipo)
        {

            string script = $@"
                Swal.fire({{
                title: '{mensaje}',
                icon: '{tipo.ToString().ToLower()}',
                showDenyButton: true,
                confirmButtonText: 'Borrar',
                denyButtonText: `Cancelar`,
                confirmButtonColor: '#305d6',  // Color del botón de confirmar
                denyButtonColor: '#d33'         // Color del botón de negar (Deny)
                }}).then((result) => {{
                if (result.isConfirmed) {{
                    __doPostBack('UpdatePanel1', 'Borrar'); // Enviar al servidor
                }} else if (result.isDenied) {{
                    __doPostBack('UpdatePanel1', 'Deny'); // Enviar al servidor
                }}
                }});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "borrarAlerta", script, true);
        }

        //metodo para manejar la alerta de cancelar
        private void AlertaCancelar(string mensaje, NotificationType tipo)
        {

            string script = $@"
                Swal.fire({{
                title: '{mensaje}',
                icon: '{tipo.ToString().ToLower()}',
                showDenyButton: true,
                confirmButtonText: 'Aceptar',
                denyButtonText: `Cancelar`,
                confirmButtonColor: '#3085d6',  // Color del botón de confirmar
                denyButtonColor: '#d33'         // Color del botón de negar (Deny)
                }}).then((result) => {{
                if (result.isConfirmed) {{
                    __doPostBack('UpdatePanel1', 'Cancelar'); // Enviar al servidor
                }} else if (result.isDenied) {{
                    __doPostBack('UpdatePanel1', 'Deny'); // Enviar al servidor
                }}
                }});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "cancelarAlerta", script, true);
        }

        //metodo para confirmar el borrado
        private void ConfirmacionDeOpciones()
        {
            string target = Request.Form["__EVENTTARGET"];
            string argument = Request.Form["__EVENTARGUMENT"];

            if (target == "UpdatePanel1") // Asegúrate de que coincida con el UpdatePanel
            {
                if (argument == "Borrar")
                {
                    BorrarPedido();
                }
                else if (argument == "Cancelar")
                { CancelarPedido(); }
                Session["IdPedidoS"] = 0;
                Response.Redirect("~/PantallaPedidoServicio/ListadoPedidoServicios.aspx");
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
            BtnNuevoPedido.Enabled = true;
            udpNuevoServ.Update();


            SqlPedidosDelCliente.SelectParameters["idCli"].DefaultValue = lblIdCli.Text;
            GrillaPedidos.DataSourceID = "SqlPedidosDelCliente";
            GrillaPedidos.AllowPaging = false;
            GrillaPedidos.DataBind();
            GrillaPedidos.AllowPaging = true;
            UpdatePanel1.Update();
            Session["ClienSeleccionado"] = true;
        }

        private void NuevoPedidoServicio()
        {
            try
            {
                bool seleccion = (bool)Session["ClienSeleccionado"];

                if (seleccion)
                {
                    Response.Redirect($"NuevoPedidoServicio.aspx?id={lblIdCli.Text}&nombre={lblNom.Text}&rs={lblRs.Text}");
                }
                else
                {
                    string mensaje = "Seleccione un cliente";
                    MostrarAlerta(mensaje, NotificationType.info);
                }
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrio un error al intentar realizar un nuevo pedido " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }

        }

        protected void BtnNuevoPedido_Click(object sender, EventArgs e)
        {
            if (lblIdCli.Text.Equals("0"))
            {
                string mensaje = "Seleccione un cliente";
                MostrarAlerta(mensaje, NotificationType.warning);
                Console.WriteLine(mensaje);
            }
            else
            {
                NuevoPedidoServicio();
            }
        }


        /*
           apartir de aca estan los metodos para: cancelar y borrar
           debajo de estos metodos se encuentra el metodo rowcommand el cual los activa
           la razon de separarlos de los metodos confirmar y modificar y ver, es que los dos
           metodos anteriores (cancelar y borrar) tiene una pregunta para confirmar la accion respectiva
       */

        //metodo Cancelar

        private void CancelarPedido()
        {
            try
            {
                string id = Session["IdPedidoS"].ToString();
                SqlPedido.UpdateParameters["idPed"].DefaultValue = id;
                SqlPedido.UpdateParameters["idEstado"].DefaultValue = "3";
                SqlPedido.Update();
                GrillaPedidos.DataBind();
                UpdatePanel1.Update();
                string mensaje = "Se cancelo el pedido de servicio con éxito";
                MostrarAlerta(mensaje, NotificationType.success);

                CargarPedidos();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cancelar el pedido: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        //borrar pedido

        private void BorrarPedido()
        {
            try
            {
                string id = Session["IdPedidoS"].ToString();
                SqlPedido.DeleteParameters["idPed"].DefaultValue = id;
                SqlPedido.DeleteParameters["visible"].DefaultValue = "0";
                SqlPedido.Delete();
                GrillaPedidos.DataBind();
                UpdatePanel1.Update();
                string mensaje = "Se borro el pedido de servicio con éxito";
                MostrarAlerta(mensaje, NotificationType.success);
                CargarPedidos();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al borrar el pedido: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }



        protected void GrillaPedidos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "Confirmar")
            {
                try
                {
                    string id = GrillaPedidos.DataKeys[index].Values["ID_PEDIDO"].ToString();
                    int estado = int.Parse(GrillaPedidos.DataKeys[index].Values["ID_ESTADO_PEDIDO"].ToString());
                    if (estado == 6)
                    {
                        Response.Redirect($"~/PantallaPedidoServicio/ConfirmarPedidoServicio.aspx?id={id}");
                    }
                    else 
                    {
                        string mensaje = "El pedido de servicio debe estar pendiente para poder modificarlo";
                        MostrarAlerta(mensaje, NotificationType.info);
                    }
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al abrir la ventana de confirmar: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
            if (e.CommandName == "Ver")
            {
                try
                {
                    string id = GrillaPedidos.DataKeys[index].Values["ID_PEDIDO"].ToString();
                    int estado = int.Parse(GrillaPedidos.DataKeys[index].Values["ID_ESTADO_PEDIDO"].ToString());

                    if (estado == 6)
                    {
                        Response.Redirect($"~/PantallaPedidoServicio/VerServicioPendiente.aspx?id={id}");
                    }
                    else if (estado == 7) { Response.Redirect($"~/PantallaPedidoServicio/VerServicioConfirmado.aspx?id={id}"); }
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al abrir la ventana de ver pedido: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }

            }
            if (e.CommandName == "Modificar")
            {
                try
                {
                    string id = GrillaPedidos.DataKeys[index].Values["ID_PEDIDO"].ToString();
                    int estado = int.Parse(GrillaPedidos.DataKeys[index].Values["ID_ESTADO_PEDIDO"].ToString());

                    if (estado == 6)
                    {
                        Response.Redirect($"~/PantallaPedidoServicio/ModificarPedidoPendiente.aspx?id={id}");
                    }
                    else 
                    {
                        string mensaje = "El pedido de servicio debe estar pendiente para poder modificarlo";
                        MostrarAlerta(mensaje, NotificationType.info);
                    }
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al abrir la ventana de modificar: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
            if (e.CommandName == "Cancel")
            {
                try
                {
                    string id = GrillaPedidos.DataKeys[index].Values["ID_PEDIDO"].ToString();
                    int estado = int.Parse(GrillaPedidos.DataKeys[index].Values["ID_ESTADO_PEDIDO"].ToString());

                    if (estado == 6)
                    {
                        Session["IdPedidoS"] = id;
                        string mensaje = "¿Está seguro de querer cancelar el pedido " + id + "?";
                        AlertaCancelar(mensaje, NotificationType.warning);
                    }
                    else
                    {
                        string mensaje = "El pedido de servicio debe estar pendiente para poder cancelarlo";
                        MostrarAlerta(mensaje, NotificationType.info);
                    }
                }catch (Exception ex) 
                {
                    string mensaje = "Ocurrió un error al intentar cancelar el pedido: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
            if (e.CommandName == "del")
            {
                try
                {
                    string id = GrillaPedidos.DataKeys[index].Values["ID_PEDIDO"].ToString();
                    int estado = int.Parse(GrillaPedidos.DataKeys[index].Values["ID_ESTADO_PEDIDO"].ToString());

                    if (estado == 3)
                    {
                        Session["IdPedidoS"] = id;
                        string mensaje = "¿Está seguro de querer borrar el pedido " + id + "?";
                        AlertaBorrar(mensaje, NotificationType.warning);
                    }
                    else
                    {
                        string mensaje = "El pedido de servicio debe estar cancelado para poder eliminarlo";
                        MostrarAlerta(mensaje, NotificationType.info);
                    }
                }catch(Exception ex) 
                {
                    string mensaje = "Ocurrió un error al intentar eliminar el pedido: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }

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

        }

        //por alguna razon sin esto no anda el cancelar, aunque no lo uso a este metodo
        protected void GrillaPedidos_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            // Salir del modo de edición
            GrillaPedidos.EditIndex = -1;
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
                string estado = DropDownList1.SelectedItem.Text;
                SqlBuscarPorEstadoDePedidos.SelectParameters["Estado"].DefaultValue = estado;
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

        protected void btnRecupPedidos_Click(object sender, EventArgs e)
        {
            try {
            Response.Redirect($"~/PantallaPedidoServicio/RecuperarPedidoServicio.aspx");
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al ir a la ventana recuperar pedido de servicio: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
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

        protected void btnUpdateDesc_Click(object sender, EventArgs e)
        {
            try
            {
                SqlPedidosDelCliente.UpdateParameters["idPed"].DefaultValue = lblIdDesVer.Text;
                SqlPedidosDelCliente.UpdateParameters["desc"].DefaultValue = tbDescVer.Text;
                SqlPedidosDelCliente.Update();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al modificar la descripción: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
                CargarPedidos();
            }
        }





        protected void SqlPedidosDelCliente_Updated(object sender, SqlDataSourceStatusEventArgs e)
        {
            if (e.AffectedRows > 0)
            {
                string mensaje = "Se modifico la descripción correctamente";
                MostrarAlerta(mensaje, NotificationType.success);
                CargarPedidos();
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