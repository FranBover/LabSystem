using CapaEntidades;
using CapaNegocios;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static LabSystemPP3.Notificacion.Enum;

namespace LabSystemPP3.PantallaVenta
{


    public partial class ListaVentasCliente : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ConfirmacionDeOpciones();
            //LblResOpe("");
            if (!IsPostBack)
            {
                VerBotonRecupProducto();
                CargarVentas();
                CargarClientes();
                Session["BusquedaEstadoVent"] = false;
            }
        }

        private void VerBotonRecupProducto()
        {
            if (Session["NombreUsuario"]!= null)
            {
                int idTipo = int.Parse(Session["IdTipoUsuario"].ToString());
                if (idTipo == 1)
                {
                    btnRecupVent.Enabled = true;
                    btnRecupVent.Visible = true;
                }
            }
            else { Response.Redirect("~/Login/Login.aspx"); }
        }

        private void CargarVentas()
        {
            try
            {
                SqlDeudas.Update();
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
                MostrarAlerta(mensaje,NotificationType.error);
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
                    __doPostBack('UpdatePanel1', 'Deny'); // Enviar al servidor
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
                    BorrarVenta();
                }
                else if (argument == "Confirmar")
                { ConfirmarVenta(); }
                else if (argument == "Cancelar")
                { CancelarVenta(); }
                Session["IDVen"] = 0;
                Session["Indice"] = 0;
                Response.Redirect("~/PantallaVenta/ListaVentasCliente.aspx");
            }

        }

        /*private void LblResOpe(string mensaje)
        {
            lblResultadoOperacion.Text = mensaje;
            updpLblResOpe.Update();
        }*/


        private DataView SeleccionarDetalleDeVenta(string id) 
        {
            SqlDetallePedido.SelectParameters["ID"].DefaultValue=id;
            DataView dv = (DataView)SqlDetallePedido.Select(DataSourceSelectArguments.Empty);
            return dv;
        }

        /*
    apartir de aca estan los metodos para: Confirmar, cancelar y borrar
    debajo de estos metodos se encuentra el metodo rowcommand el cual los activa
    la razon de separarlos de los metodos vender y modificar, es que los tres
    metodos anteriores tiene una pregunta para confirmar la accion respectiva
*/

        //metodo Confirmar

        private void ConfirmarVenta()
        {
            string idVenta = Session["IDVen"].ToString();
            int index=int.Parse(Session["Indice"].ToString());
            string idPedio = GrillaVentas.DataKeys[index].Values["ID_PEDIDO"].ToString();
            DataTable dt = SeleccionarDetalleDeVenta(idPedio).ToTable();
                try
                {

                    SqlOperacionesV.UpdateParameters["idVenta"].DefaultValue = idVenta;
                    SqlOperacionesV.UpdateParameters["idEstado"].DefaultValue = "2";
                    SqlOperacionesV.Update();
                    CargarVentas();
                    UpdatePanel1.Update();
                    SqlPedidosDelCliente.UpdateParameters["idPed"].DefaultValue = GrillaVentas.DataKeys[index].Values["ID_PEDIDO"].ToString();
                    SqlPedidosDelCliente.UpdateParameters["idEstado"].DefaultValue = "5";
                    SqlPedidosDelCliente.Update();
                    
                    string mensaje = "Se abono la venta con exito";
                    MostrarAlerta(mensaje, NotificationType.success);

                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al abonar la venta: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
                try
                {
                    SqlOperacionesV.SelectParameters["idVenta"].DefaultValue = idVenta;
                    SqlOperacionesV.SelectParameters["idPedido"].DefaultValue = GrillaVentas.DataKeys[index].Values["ID_PEDIDO"].ToString();

                    DataView dataView = (DataView)SqlOperacionesV.Select(DataSourceSelectArguments.Empty);

                    if (dataView.Count > 0)
                    {
                        int resultado = Convert.ToInt32(dataView[0][0]);

                        if (resultado == 1)
                        {
                            SqlPedidoServicio.InsertParameters["idCli"].DefaultValue = GrillaVentas.DataKeys[index].Values["ID_CLIENTE"].ToString();
                            SqlPedidoServicio.InsertParameters["idtipo"].DefaultValue = "4";
                            SqlPedidoServicio.InsertParameters["calle"].DefaultValue = null;
                            SqlPedidoServicio.InsertParameters["altura"].DefaultValue = null;
                            SqlPedidoServicio.InsertParameters["titulo"].DefaultValue = "Venta " + GrillaVentas.DataKeys[index].Values["Fecha_Confirmacion"].ToString();
                            SqlPedidoServicio.InsertParameters["desc"].DefaultValue = null;
                            SqlPedidoServicio.InsertParameters["fechaPed"].DefaultValue = GrillaVentas.DataKeys[index].Values["Fecha_Confirmacion"].ToString();
                            DateTime fecha = DateTime.Parse(SqlPedidoServicio.InsertParameters["fechaPed"].DefaultValue = GrillaVentas.DataKeys[index].Values["Fecha_Confirmacion"].ToString());
                            fecha.AddDays(90);
                            SqlPedidoServicio.InsertParameters["fechaSer"].DefaultValue = fecha.ToString();
                            SqlPedidoServicio.InsertParameters["idVenta"].DefaultValue = idVenta;
                            lblIdPedido.Text = GrillaVentas.DataKeys[index].Values["ID_PEDIDO"].ToString();
                            SqlPedidoServicio.Insert();
                        }
                    }

                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al cargar el servicio preventivo: " + ex;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
        }

        //metodo Cancelar

        private void CancelarVenta()
        {
            try
            {
                int index = int.Parse(Session["Indice"].ToString());
                string idVenta = Session["IDVen"].ToString();
                SqlOperacionesV.UpdateParameters["idVenta"].DefaultValue = idVenta;
                SqlOperacionesV.UpdateParameters["idEstado"].DefaultValue = "3";
                SqlOperacionesV.Update();
                CargarVentas();
                UpdatePanel1.Update();
                SqlPedidosDelCliente.UpdateParameters["idPed"].DefaultValue = GrillaVentas.DataKeys[index].Values["ID_PEDIDO"].ToString();
                SqlPedidosDelCliente.UpdateParameters["idEstado"].DefaultValue = "9";
                SqlPedidosDelCliente.Update();
                string mensaje = "Se cancelo la venta con exito";
                MostrarAlerta(mensaje, NotificationType.success);
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cancelar la venta: " + ex.Message;
                MostrarAlerta (mensaje, NotificationType.error);
            }
        }

        //borrar pedido

        private void BorrarVenta()
        {
            try
            {
                int index = int.Parse(Session["Indice"].ToString());
                string idVenta = Session["IDVen"].ToString();
                string idPedido = GrillaVentas.DataKeys[index].Values["ID_PEDIDO"].ToString();
                SqlOperacionesV.DeleteParameters["idVenta"].DefaultValue = idVenta;
                SqlOperacionesV.DeleteParameters["visible"].DefaultValue = "0";
                SqlOperacionesV.Delete();
                SqlPedidosDelCliente.DeleteParameters["idPed"].DefaultValue= idPedido;
                SqlPedidosDelCliente.DeleteParameters["visible"].DefaultValue = "0";
                SqlPedidosDelCliente.Delete();
                CargarVentas();
                UpdatePanel1.Update();
                string mensaje = "Se borro la venta con exito";
                MostrarAlerta(mensaje, NotificationType.success);
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al intentar borrar la venta: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }


        protected void GrillaVentas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            int ver = 0;
            // int index = 0;
            string idPedido = "";
            string idVenta = "";
            string idPago = "";
            string fechaVenta = "";
            string fechaPago = "";
            string fechaConfirmacionPago = "";
            string total = "";
            string estadoVenta = "";
            string empleado = "";
            string instalacion = "";
            string viatico = "";
            string iva = "";
            string precioIva = "";
            string precioProductos = "";
            if (e.CommandName == "VerVenta" || e.CommandName == "Modificar"
                || e.CommandName == "Borrar" || e.CommandName == "Abonar" || e.CommandName == "Cancelar")
            {
                ver = 0;

                GridViewRow row = GrillaVentas.Rows[index];
                idPedido = GrillaVentas.DataKeys[index].Values["ID_PEDIDO"].ToString();
                idVenta = GrillaVentas.DataKeys[index].Values["ID_VENTA"].ToString();
                fechaVenta = GrillaVentas.DataKeys[index].Values["FECHA_VENTA"].ToString();
                fechaPago = GrillaVentas.DataKeys[index].Values["Fecha_Pago"].ToString();
                fechaConfirmacionPago = GrillaVentas.DataKeys[index].Values["Fecha_Confirmacion"].ToString();
                total = GrillaVentas.DataKeys[index].Values["Total"].ToString();
                estadoVenta = GrillaVentas.DataKeys[index].Values["id_estado_ven"].ToString();
                empleado= GrillaVentas.DataKeys[index].Values["idEmpleado"].ToString();
                instalacion = GrillaVentas.DataKeys[index].Values["instalacion"].ToString();
                viatico = GrillaVentas.DataKeys[index].Values["viatico"].ToString();
                iva = GrillaVentas.DataKeys[index].Values["IVA"].ToString();
                precioIva = GrillaVentas.DataKeys[index].Values["precioIVA"].ToString();
                precioProductos = GrillaVentas.DataKeys[index].Values["TotalPedido"].ToString();
            }

            if (e.CommandName == "VerVenta")
            {
                try
                {
                    Response.Redirect($"~/PantallaVenta/VerVenta.aspx?ID_PEDIDO={idPedido}&FECHA_VENTA={fechaVenta}" +
                        $"&Fecha_Pago={fechaPago}&Total={total}&id_estado_ven={estadoVenta}&ID_VENTA={idVenta}&empleado={empleado}"+
                        $"&instalacion={instalacion}&viatico={viatico}&IVA={iva}&precioIVA={precioIva}&TotalPedido={precioProductos}");
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al intentar ver la venta: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
            else if (e.CommandName == "Modificar")
            {
                if (estadoVenta.Equals("4") || estadoVenta.Equals("1"))
                {
                    try
                    {
                        Response.Redirect($"~/PantallaVenta/ModificarVenta.aspx?ID_PEDIDO={idPedido}&FECHA_VENTA={fechaVenta}" +
                                        $"&Fecha_Pago={fechaPago}&Total={total}&id_estado_ven={estadoVenta}&ID_VENTA={idVenta}" +
                                        $"&instalacion={instalacion}&viatico={viatico}&IVA={iva}&precioIVA={precioIva}&TotalPedido={precioProductos}");
                    }
                    catch (Exception ex)
                    {
                        string mensaje = "Ocurrió un error al intentar modificar la venta: " + ex.Message;
                        MostrarAlerta(mensaje, NotificationType.error);
                    }
                }
                else
                {
                    string mensaje = "La venta debe estar pendiente o adeudada para poder ser modificada";
                    MostrarAlerta(mensaje, NotificationType.info);
                }
            }
            else if (e.CommandName == "Borrar")
            {
                if (estadoVenta.Equals("3"))
                {
                    Session["IDVen"] = idVenta;
                    Session["Indice"] = index;
                    string mensaje = "¿Está seguro de querer borrar la venta?";
                    AlertaBorrar(mensaje, NotificationType.warning);
                }
                else
                {
                    string mensaje = "La venta debe estar cancelada para poder ser borrada";
                    MostrarAlerta(mensaje, NotificationType.info);
                }
            }
            else if (e.CommandName == "Abonar")
            {
                if (estadoVenta.Equals("1") || estadoVenta.Equals("4"))
                {
                    Session["IDVen"] = idVenta;
                    Session["Indice"] = index;
                    string mensaje = "¿Está seguro de querer abonar la venta?";
                    AlertaConfirmar(mensaje, NotificationType.warning);
                }
                else
                {
                    string mensaje = "La venta debe estar pendiente o adeudada para poder ser abonada";
                    MostrarAlerta(mensaje, NotificationType.info);
                }

            }
            else if (e.CommandName == "Cancelar")
            {
                if (estadoVenta.Equals("1")|| estadoVenta.Equals("4"))
                {
                    Session["IDVen"] = idVenta;
                    Session["Indice"] = index;
                    string mensaje = "¿Está seguro de querer cancelar la venta?";
                    AlertaCancelar(mensaje, NotificationType.warning);
                }
                else
                {
                    string mensaje = "La venta debe estar pendiente o adeudada para poder ser cancelada";
                    MostrarAlerta(mensaje, NotificationType.info);
                }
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
                gvDeuda.Enabled = false;
                gvDeuda.Visible = false;
                btnVerdeudas.Enabled = false;
                btnVerdeudas.Visible = false;
                CargarVentas();
                CargarClientes();
                UpdatePanel1.Update();
                UpdatePanel2.Update();
                UpdatePanel4.Update();
            }
        }
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            BuscarCliente();
        }



        protected void GrillaClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            try {
                btnVerdeudas.Enabled = true;
                btnVerdeudas.Visible = true;
                lblId.Text = this.GrillaClientes.DataKeys[GrillaClientes.SelectedIndex].Values["ID_CLIENTE"].ToString();
                Session["idCliVenta"] = this.GrillaClientes.DataKeys[GrillaClientes.SelectedIndex].Values["ID_CLIENTE"].ToString();

                SqlVentas.SelectParameters["idCli"].DefaultValue = this.GrillaClientes.DataKeys[GrillaClientes.SelectedIndex].Values["ID_CLIENTE"].ToString();

                GrillaVentas.DataSourceID = "SqlVentas";
                GrillaVentas.AllowPaging = false;
                GrillaVentas.DataBind();
                GrillaVentas.AllowPaging = true;
                UpdatePanel1.Update();
            } catch (Exception ex) { throw; }
            
        }


        protected void GrillaVentas_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {

            GrillaVentas.PageIndex = e.NewPageIndex;
            if (lblId.Text.Equals(""))
            {
                bool busquedaEsatdo = (bool)Session["BusquedaEstadoVent"];
                if (busquedaEsatdo)
                {
                    CargarVentasPorEstado();
                }
                else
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

        protected void btnVerdeudas_Click(object sender, EventArgs e)
        {
            try
            {
                SqlDeudas.SelectParameters["idCli"].DefaultValue = Session["idCliVenta"].ToString();
                gvDeuda.DataSourceID = null;
                gvDeuda.DataSource = SqlDeudas;
                gvDeuda.DataBind();
                gvDeuda.Visible = true;
                gvDeuda.Enabled = true;
                UpdatePanel4.Update();
                if (gvDeuda.Rows.Count == 0)
                {
                    string mensaje = "El cliente no cuenta con deudas";
                    MostrarAlerta(mensaje, NotificationType.error);
                }
                else 
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "mostrarModal", "mostrarModalDeudas();", true);
                }
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al ver las deudas del cliente: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        protected void gvDeuda_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                gvDeuda.PageIndex = e.NewPageIndex;
                gvDeuda.DataSource = SqlDeudas;
                gvDeuda.DataBind();
                UpdatePanel4.Update();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cambiar de página la tabla de deudas: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        protected void SqlPedidoServicio_Inserted(object sender, SqlDataSourceStatusEventArgs e)
        {
            if (e.AffectedRows > 0)
            {
                try
                {
                    int Id = Convert.ToInt32(e.Command.Parameters["@IDPedido"].Value);
                    SqlPedidoServicio.SelectParameters["idPedidoVent"].DefaultValue = lblIdPedido.Text;
                    SqlPedidoServicio.DataSourceMode = SqlDataSourceMode.DataReader;
                    SqlDataReader reader;
                    reader = (SqlDataReader)SqlPedidoServicio.Select(DataSourceSelectArguments.Empty);
                    while (reader.Read())
                    {

                        SqlDetallePedidoServicio.InsertParameters["IdPed"].DefaultValue = Id.ToString();
                        SqlDetallePedidoServicio.InsertParameters["cantidad"].DefaultValue = reader["CANTIDAD"].ToString();
                        SqlDetallePedidoServicio.InsertParameters["idProd"].DefaultValue = reader["IdProd"].ToString();
                        SqlDetallePedidoServicio.InsertParameters["nombre"].DefaultValue = reader["nombreProd"].ToString();
                        SqlDetallePedidoServicio.InsertParameters["codigo"].DefaultValue = reader["COD_PROD"].ToString();
                        SqlDetallePedidoServicio.Insert();
                    }
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al registrar el detalle del servicio preventivo: " + ex.Message;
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
            Session["BusquedaEstadoVent"] = false;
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
            Session["BusquedaEstadoVent"] = false;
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

        private void CargarVentasPorEstado()
        {
            try
            {
                string estado = DropDownList1.SelectedItem.Text;
                SqlBuscarPorEstadoDeVentas.SelectParameters["Estado"].DefaultValue = estado;

                GrillaVentas.DataSourceID = null;
                GrillaVentas.DataSource = SqlBuscarPorEstadoDeVentas;
                GrillaVentas.DataBind();
                UpdatePanel1.Update();
                lblId.Text = "";
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cargar el pedido de venta por su estado: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        protected void btnBuscarPorEstado_Click(object sender, EventArgs e)
        {
            CargarVentasPorEstado();
            Session["BusquedaEstadoVent"] = true;
        }

        protected void BtnLimp_Click(object sender, EventArgs e)
        {
            lblId.Text = "";
            tbBuscaPedido.Text = "";
            GrillaVentas.DataSource = null;
            GrillaVentas.DataSourceID = null;
            GrillaVentas.DataBind();
            CargarVentas();
            Session["BusquedaEstadoVent"] = false;
        }

        protected void btnRecupVent_Click(object sender, EventArgs e)
        {
            try {
            Response.Redirect($"~/PantallaVenta/RecuperarVenta.aspx");
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al ir a la ventana recuperar venta: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }
    }
}