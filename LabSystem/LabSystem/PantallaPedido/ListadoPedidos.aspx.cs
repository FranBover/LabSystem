using CapaEntidades;
using CapaNegocios;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static LabSystemPP3.Notificacion.Enum;

namespace LabSystemPP3.PantallaPedido
{
    public partial class ListadoPedidos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            ConfirmacionDeOpciones();
            LblResOpe("");
            if (!IsPostBack)
            {
                string mensaje = Request.QueryString["mensaje"];
                if (!string.IsNullOrEmpty(mensaje))
                {
                    MostrarAlerta(mensaje, NotificationType.success);
                }
                CargarPedidos();
                CargarClientes();
                VerBotonRecupProducto();
                Session["BusquedaEstado"] = false;
            }

        }

        private void VerBotonRecupProducto()
        {
            if (Session["IdTipoUsuario"]!=null) {
                int idTipo = int.Parse(Session["IdTipoUsuario"].ToString());
                if (idTipo == 1)
                {
                    btnRecupPedidos.Enabled = true;
                    btnRecupPedidos.Visible = true;
                }
                else { Response.Redirect("~/Login/Login.aspx"); }
            }
        }

        private void CargarClientes()
        {
            try
            {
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
        private void CargarPedidos()
        {
            try
            {
                GrillaPedidos.DataSourceID = null;
                GrillaPedidos.DataSource = SqlPedido;
                GrillaPedidos.DataBind();
                UpdatePanel1.Update();
                Session["BusquedaEstado"] = false;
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

        //metodo para manejar la alerta de confirmar
        private void AlertaConfirmar(string mensaje, NotificationType tipo)
        {

            string script = $@"
                Swal.fire({{
                title: '{mensaje}',
                icon: '{tipo.ToString().ToLower()}',
                showDenyButton: true,
                confirmButtonText: 'Confirmar',
                denyButtonText: `Cancelar`,
                confirmButtonColor: '#3085d6',  // Color del botón de confirmar
                denyButtonColor: '#d33'         // Color del botón de negar (Deny)
                }}).then((result) => {{
                if (result.isConfirmed) {{
                    __doPostBack('UpdatePanel1', 'Confirmar'); // Enviar al servidor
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
                if (argument == "Borrar")
                {
                    BorrarPedido();
                }
                else if (argument == "Confirmar")
                { ConfirmarPedido(); }
                else if (argument == "Cancelar")
                { CancelarPedido(); }
                Session["Indice"] = 0;
                Response.Redirect("~/PantallaPedido/ListadoPedidos.aspx");
            }
        }
        private void LblResOpe(string mensaje)
        {
            lblResultadoOperacion.Text = mensaje;
            updpLblResOpe.Update();
        }
        /*
            apartir de aca estan los metodos para: Confirmar, cancelar y borrar
            debajo de estos metodos se encuentra el metodo rowcommand el cual los activa
            la razon de separarlos de los metodos vender y modificar, es que los tres
            metodos anteriores tiene una pregunta para confirmar la accion respectiva
        */

        //metodo Confirmar

        private void ConfirmarPedido()
        {
            try
            {
                int indice = int.Parse(Session["Indice"].ToString());
                SqlPedidosDelCliente.UpdateParameters["idPed"].DefaultValue = GrillaPedidos.DataKeys[indice].Values["ID_PEDIDO"].ToString();
                SqlPedidosDelCliente.UpdateParameters["idEstado"].DefaultValue = "8";
                SqlPedidosDelCliente.Update();

                GrillaPedidos.DataSource = null;
                GrillaPedidos.DataBind();
                CargarPedidos();
                UpdatePanel1.Update();
                Response.Redirect("~/PantallaPedido/ListadoPedidos.aspx");
                string mensaje = "Se confirmo el pedido con exito";
                MostrarAlerta(mensaje, NotificationType.success);
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al confirmar el pedido: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        //metodo Cancelar

        private void CancelarPedido()
        {
            try
            {
                int indice = int.Parse(Session["Indice"].ToString());
                SqlDetallePedido.SelectParameters["ID"].DefaultValue = GrillaPedidos.DataKeys[indice].Values["ID_PEDIDO"].ToString();
                SqlDetallePedido.DataSourceMode = SqlDataSourceMode.DataReader;
                SqlDataReader reader;
                reader = (SqlDataReader)SqlDetallePedido.Select(DataSourceSelectArguments.Empty);
                while (reader.Read())
                {
                    SqlDetallePedido.UpdateParameters["idProd"].DefaultValue = reader["IdProd"].ToString();
                    SqlDetallePedido.UpdateParameters["cantPed"].DefaultValue = reader["CANTIDAD"].ToString();
                    SqlDetallePedido.UpdateParameters["idStock"].DefaultValue = reader["ID_STOCK"].ToString();
                    SqlDetallePedido.Update();
                }

                SqlPedidosDelCliente.UpdateParameters["idPed"].DefaultValue = GrillaPedidos.DataKeys[indice].Values["ID_PEDIDO"].ToString();
                SqlPedidosDelCliente.UpdateParameters["idEstado"].DefaultValue = "3";
                SqlPedidosDelCliente.Update();
                GrillaPedidos.DataSource = null;
                GrillaPedidos.DataBind();
                CargarPedidos();
                UpdatePanel1.Update();
                Response.Redirect("~/PantallaPedido/ListadoPedidos.aspx");
                string mensaje = "Se cancelo el pedido con exito";
                MostrarAlerta(mensaje, NotificationType.success);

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
                int indice = int.Parse(Session["Indice"].ToString());
                //string id = Session["IdPedido"].ToString();
                SqlPedidosDelCliente.DeleteParameters["idPed"].DefaultValue = GrillaPedidos.DataKeys[indice].Values["ID_PEDIDO"].ToString();
                SqlPedidosDelCliente.DeleteParameters["visible"].DefaultValue = "0";
                SqlPedidosDelCliente.Delete();
                GrillaPedidos.DataSource = null;
                GrillaPedidos.DataBind();
                CargarPedidos();
                string mensaje = "Se borro el pedido con exito";
                MostrarAlerta(mensaje, NotificationType.success);
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al borrar el pedido: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        protected void GrillaPedidos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Confirmar")
            {
                try
                {
                    int index = Convert.ToInt32(e.CommandArgument);
                    GridViewRow fila = GrillaPedidos.Rows[index];
                    string estado = GrillaPedidos.DataKeys[index].Values["DESCRIPCION_ESTADO_PEDIDO"].ToString();

                    if (estado.Equals("Pendiente"))
                    {
                        Session["Indice"] = index;
                        string mensaje = "¿Está seguro de querer confirmar el pedido " + GrillaPedidos.DataKeys[index].Values["ID_PEDIDO"].ToString() + "?";
                        AlertaConfirmar(mensaje, NotificationType.warning);
                    }
                    else
                    {
                        string mensaje = "El pedido debe estar pendiente para poder confirmarlo";
                        MostrarAlerta(mensaje, NotificationType.info);
                    }
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al intentar confirmar el pedido: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
            if (e.CommandName == "Cancel")
            {
                try
                {
                    int index = Convert.ToInt32(e.CommandArgument);
                    GridViewRow fila = GrillaPedidos.Rows[index];
                    string estado = GrillaPedidos.DataKeys[index].Values["DESCRIPCION_ESTADO_PEDIDO"].ToString();

                    if (estado.Equals("Pendiente"))
                    {
                        Session["Indice"] = index;
                        string mensaje = "¿Está seguro de querer cancelar el pedido " +
                            GrillaPedidos.DataKeys[index].Values["ID_PEDIDO"].ToString() + "?";
                        AlertaCancelar(mensaje, NotificationType.warning);
                    }
                    else
                    {
                        string mensaje = "El pedido debe estar pendiente para poder cancelarlo";
                        MostrarAlerta(mensaje, NotificationType.info);
                    }
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al intentar cancelar el pedido: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
            if (e.CommandName == "Vender")
            {
                try
                {
                    int index = Convert.ToInt32(e.CommandArgument);
                    GridViewRow fila = GrillaPedidos.Rows[index];
                    string estado = GrillaPedidos.DataKeys[index].Values["DESCRIPCION_ESTADO_PEDIDO"].ToString();

                    if (estado.Equals("Confirmado"))
                    {


                        Response.Redirect($"~/PantallaVenta/NuevaVenta.aspx?" +
                        $"IdPedido={GrillaPedidos.DataKeys[index].Values["ID_PEDIDO"].ToString()}" +
                        $"&IdCliente={GrillaPedidos.DataKeys[index].Values["ID_CLIENTE"].ToString()}" +
                        $"&Fecha={GrillaPedidos.DataKeys[index].Values["FECHA_PEDIDO"].ToString()}" +
                        $"&Cliente={GrillaPedidos.DataKeys[index].Values["NOM_CLIENTE"].ToString()}" +
                        $"&Rs={GrillaPedidos.DataKeys[index].Values["RAZON_SOCIAL"].ToString()}" +
                        $"&Ambito={GrillaPedidos.DataKeys[index].Values["priv_pub"].ToString()}" +
                        $"&Total={GrillaPedidos.DataKeys[index].Values["TOTAL"].ToString()}" +
                        $"&Descripcion={GrillaPedidos.DataKeys[index].Values["ID_CLIENTE"].ToString()}");
                    }
                    else
                    {
                        string mensaje = "El pedido debe estar confirmado para poder cargar los datos de la venta";
                        MostrarAlerta(mensaje, NotificationType.info);
                    }
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al abrir la ventana de venta: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
            if (e.CommandName == "Delete")
            {
                try
                {
                    int index = Convert.ToInt32(e.CommandArgument);
                    GridViewRow fila = GrillaPedidos.Rows[index];
                    string estado = GrillaPedidos.DataKeys[index].Values["DESCRIPCION_ESTADO_PEDIDO"].ToString();

                    if (estado.Equals("Cancelado"))
                    {
                        Session["Indice"] = index;
                        string mensaje = "¿Está seguro de querer borrar el pedido" + GrillaPedidos.DataKeys[index].Values["ID_PEDIDO"].ToString() + "?";
                        AlertaBorrar(mensaje, NotificationType.warning);
                    }
                    else
                    {
                        if (estado.Equals("Venta cancelada"))
                        {
                            string mensaje = "El pedido ya se ha registrado en una venta, elimine la venta para eliminar el pedido";
                            MostrarAlerta(mensaje, NotificationType.info);
                        }
                        else
                        {
                            string mensaje = "El pedido debe estar cancelado para poder eliminarlo";
                            MostrarAlerta(mensaje, NotificationType.info);
                        }
                    }
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al intentar eliminar el pedido: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
            if (e.CommandName == "Modificar")
            {
                try
                {
                    int index = Convert.ToInt32(e.CommandArgument);
                    GridViewRow fila = GrillaPedidos.Rows[index];
                    string estado = GrillaPedidos.DataKeys[index].Values["DESCRIPCION_ESTADO_PEDIDO"].ToString();

                    if (estado.Equals("Pendiente"))
                    {

                        Response.Redirect($"~/PantallaPedido/PedidoVentaModificar.aspx?" +
                        $"IdPedido={GrillaPedidos.DataKeys[index].Values["ID_PEDIDO"].ToString()}" +
                        $"&IdCliente={GrillaPedidos.DataKeys[index].Values["ID_CLIENTE"].ToString()}" +
                        $"&Fecha={GrillaPedidos.DataKeys[index].Values["FECHA_PEDIDO"].ToString()}" +
                        $"&Cliente={GrillaPedidos.DataKeys[index].Values["NOM_CLIENTE"].ToString()}" +
                        $"&Rs={GrillaPedidos.DataKeys[index].Values["RAZON_SOCIAL"].ToString()}" +
                        $"&Ambito={GrillaPedidos.DataKeys[index].Values["priv_pub"].ToString()}" +

                        $"&Total={GrillaPedidos.DataKeys[index].Values["TOTAL"].ToString()}" +
                        $"&Descripcion={GrillaPedidos.DataKeys[index].Values["DESCRIPCION"].ToString()}");
                    }
                    else
                    {
                        string mensaje = "El pedido debe estar pendiente para poder modificarlo";
                        MostrarAlerta(mensaje, NotificationType.info);
                    }
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al abrir la ventana de modificacion: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }

            if (e.CommandName == "Ver")
            {
                try
                {
                    int index = Convert.ToInt32(e.CommandArgument);
                    GridViewRow fila = GrillaPedidos.Rows[index];

                    Response.Redirect($"~/PantallaPedido/VerPedido.aspx?" +
                        $"IdPedido={GrillaPedidos.DataKeys[index].Values["ID_PEDIDO"].ToString()}" +
                        $"&IdCliente={GrillaPedidos.DataKeys[index].Values["ID_CLIENTE"].ToString()}" +
                        $"&Fecha={GrillaPedidos.DataKeys[index].Values["FECHA_PEDIDO"].ToString()}" +
                        $"&Cliente={GrillaPedidos.DataKeys[index].Values["NOM_CLIENTE"].ToString()}" +
                        $"&Rs={GrillaPedidos.DataKeys[index].Values["RAZON_SOCIAL"].ToString()}" +
                        $"&Ambito={GrillaPedidos.DataKeys[index].Values["priv_pub"].ToString()}" +
                        $"&Total={GrillaPedidos.DataKeys[index].Values["TOTAL"].ToString()}" +
                        $"&Descripcion={GrillaPedidos.DataKeys[index].Values["DESCRIPCION"].ToString()}");
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al abrir la ventana de modificacion: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }

            }

            if (e.CommandName == "Descripcion")
            {
                try
                {
                    int index = Convert.ToInt32(e.CommandArgument);
                    tbDescVer.Text = GrillaPedidos.DataKeys[index].Values["DESCRIPCION"].ToString();
                    idPedGuardarDesc.Text = GrillaPedidos.DataKeys[index].Values["ID_PEDIDO"].ToString();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "mostrarModal", "mostrarModalDesc();", true);
                }
                catch (Exception ex)
                {
                    string msg = "Ocurrió un error al abrir la ventana Ver descripción: " + ex.Message;
                    MostrarAlerta(msg, NotificationType.error);
                }
            }
        }

        //eliminar el pedido

        protected void GrillaPedidos_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
        }


        //por alguna razon sin esto no anda el cancelar, aunque no lo uso a este metodo
        protected void GrillaPedidos_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            // Salir del modo de edición
            GrillaPedidos.EditIndex = -1;

            // Recargar los datos en el GridView
            CargarPedidos();

            // Actualizar el UpdatePanel si es necesario
            UpdatePanel1.Update();
        }



        protected void GrillaPedidos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GrillaPedidos.PageIndex = e.NewPageIndex;

            if (lblId.Text.Equals(""))
            {
                bool busquedaEsatdo = (bool)Session["BusquedaEstado"];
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
                    GrillaPedidos.DataSourceID = null;
                    GrillaPedidos.DataSource = SqlPedidosDelCliente;
                    GrillaPedidos.DataBind();
                    UpdatePanel1.Update();
                    Session["BusquedaEstado"] = false;
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al cambiar de página en la tabla pedidos: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }

        }

        protected void GrillaClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string idCliente = this.GrillaClientes.DataKeys[GrillaClientes.SelectedIndex].Values["ID_CLIENTE"].ToString();

                lblId.Text = idCliente;
                lblAmb.Text = this.GrillaPedidos.DataKeys[GrillaClientes.SelectedIndex].Values["priv_pub"].ToString();
                lblNom.Text = this.GrillaPedidos.DataKeys[GrillaClientes.SelectedIndex].Values["NOM_CLIENTE"].ToString();
                lblRs.Text = this.GrillaPedidos.DataKeys[GrillaClientes.SelectedIndex].Values["RAZON_SOCIAL"].ToString();
                UPPCli.Update();

                SqlPedidosDelCliente.SelectParameters["idCli"].DefaultValue = idCliente.ToString();
                GrillaPedidos.DataSourceID = "SqlPedidosDelCliente";
                GrillaPedidos.AllowPaging = false;
                GrillaPedidos.DataBind();
                GrillaPedidos.AllowPaging = true;
                UpdatePanel1.Update();
                Session["BusquedaEstado"] = false;
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al seleccionar un cliente: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }


        private void BuscarClienteNombre()
        {
            try
            {
                // Cambiar el parámetro de búsqueda antes de enlazar la nueva fuente de datos
                SqlDataSource1.SelectParameters["Nombre"].DefaultValue = txtBuscar.Text;

                // Desvincular cualquier DataSource previamente asignado
                GrillaClientes.DataSourceID = null;
                GrillaClientes.DataSource = SqlDataSource1;  // Asignar directamente el SqlDataSource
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

        protected void btnBuscar_Click(object sender, EventArgs e)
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
                lblId.Text = "";
                // Desvincular cualquier DataSource previamente asignado
                GrillaClientes.DataSourceID = null;
                GrillaClientes.DataSource = null;  // Asignar directamente el SqlDataSource
                GrillaClientes.DataBind();  // Enlazar los datos
                CargarClientes();
                UpdatePanel2.Update();
                CargarPedidos();

                UpdatePanel1.Update();
            }
        }

        protected void BtnNuevoPedido_Click(object sender, EventArgs e)
        {
            if (!lblId.Text.Equals(""))
            {
                try
                {
                    Session["Pedidos"] = null;
                    Response.Redirect($"GestorPedidoVenta.aspx?NOM_CLIENTE={lblNom.Text}&priv_pub={lblAmb.Text}&ID_CLIENTE={lblId.Text}" +
                                            $"&Rs={lblRs.Text}");
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al realizar un nuevo pedido: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
            else
            {
                string mensaje = "Seleccione un cliente";
                MostrarAlerta(mensaje, NotificationType.info);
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

        private void CargarPedidoID()
        {
            try
            {
                SqlBuscarPedidoId.SelectParameters["idPed"].DefaultValue = tbBuscaPedido.Text;

                GrillaPedidos.DataSourceID = null;
                GrillaPedidos.DataSource = SqlBuscarPedidoId;
                GrillaPedidos.DataBind();
                UpdatePanel1.Update();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cargar el pedido de venta por su codigo: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
            Session["BusquedaEstado"] = false;
        }

        protected void btnBuscarPedido_Click(object sender, EventArgs e)
        {
            if (tbBuscaPedido.Text.Equals(""))
            {
                CargarPedidos();
            }
            else
            {
                lblId.Text = "";
                CargarPedidoID();
            }
            Session["BusquedaEstado"] = false;
        }

        private void CargarPedidosPorEstado()
        {
            try
            {
                string estado = DropDownList1.SelectedItem.Text;
                SqlBuscarPorEstadoDePedidos.SelectParameters["Estado"].DefaultValue = estado;

                GrillaPedidos.DataSourceID = null;
                GrillaPedidos.DataSource = SqlBuscarPorEstadoDePedidos;
                GrillaPedidos.DataBind();
                UpdatePanel1.Update();
                lblId.Text = "";
                UPPCli.Update();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cargar el pedido de venta por su estado: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        protected void btnBuscarPorEstado_Click(object sender, EventArgs e)
        {
            CargarPedidosPorEstado();
            Session["BusquedaEstado"] = true;
        }

        protected void BtnLimp_Click(object sender, EventArgs e)
        {
            lblId.Text = "";
            tbBuscaPedido.Text = "";
            UPPCli.Update();
            GrillaPedidos.DataSource = null;
            GrillaPedidos.DataSourceID = null;
            GrillaPedidos.DataBind();
            CargarPedidos();
        }

        protected void GrillaClientes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Select")
            {
                int index = Convert.ToInt32(e.CommandArgument);

                try
                {

                    string idCliente = GrillaClientes.DataKeys[index].Values["ID_CLIENTE"].ToString();
                    string privPub = GrillaClientes.DataKeys[index].Values["priv_pub"].ToString();
                    string nomCliente = GrillaClientes.DataKeys[index].Values["NOM_CLIENTE"].ToString();
                    string razonSocial = GrillaClientes.DataKeys[index].Values["RAZON_SOCIAL"].ToString();

                    lblId.Text = idCliente;
                    lblAmb.Text = privPub;
                    lblNom.Text = nomCliente;
                    lblRs.Text = razonSocial;
                    UPPCli.Update();

                    SqlPedidosDelCliente.SelectParameters["idCli"].DefaultValue = idCliente;
                    GrillaPedidos.DataSourceID = null;
                    GrillaPedidos.DataSource = SqlPedidosDelCliente;
                    GrillaPedidos.DataBind();
                    UpdatePanel1.Update();

                    Session["BusquedaEstado"] = false;
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al seleccionar un cliente: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
        }

        protected void btnRecupPedidos_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect($"~/PantallaPedido/RecuperarPedido.aspx");
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al ir a la ventana recuperar pedidos: " + ex.Message;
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

        protected void btnGuardarDesc_Click(object sender, EventArgs e)
        {
            try
            {
                SqlModificarDescipcionDelPedido.UpdateParameters["idPedido"].DefaultValue = idPedGuardarDesc.Text;
                SqlModificarDescipcionDelPedido.UpdateParameters["desc"].DefaultValue = tbDescVer.Text;
                SqlModificarDescipcionDelPedido.Update();
                string mensaje = "Se modifico la descripción";
                MostrarAlerta(mensaje, NotificationType.success);
                CargarPedidos();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cerrar la modificar la descripción: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }
    }
}