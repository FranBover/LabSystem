using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static LabSystemPP3.Notificacion.Enum;
using CapaNegocios;
using System.Web.Services.Description;

namespace LabSystemPP3.PantallaPedido
{
    public partial class RecuperarPedido : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ConfirmacionDeOpciones();
            if (Session["MensajeRecuperarPedido"] !=null) { ErrorlRecuperar(); }
            if (!IsPostBack)
            {
                string mensaje = Request.QueryString["mensaje"];
                if (!string.IsNullOrEmpty(mensaje))
                {
                    MostrarAlerta(mensaje, NotificationType.success);
                }
                CargarPedidos();
                CargarClientes();
                Session["BusquedaEstado"] = false;
                Session["MensajeRecuperarPedido"] = null;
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
        private void ErrorlRecuperar() 
        {
           // string productos = Session["MensajeRecuperarPedido"].ToString();
            /*string mensaje= "Los siguientes productos no cuentan con stock suficiente como para recuperar el pedido: aumente el stock o modifique el pedido para poder recuperarlo.";
            
            MostrarAlerta(mensaje, NotificationType.error);
            Session["MensajeRecuperarPedido"] = null;*/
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
                    RecuperarPedidos();
                }
                Session["Indice"] = 0;
            }
        }

        //borrar pedido

        private void RecuperarPedidos()
        {
            try
            {
                int indice = int.Parse(Session["Indice"].ToString());
                List<String> nombres = new List<String>();
                bool haystock= true;
                int resultado;

                StockNegocio sn = new StockNegocio();

                SqlDetallePedido.SelectParameters["ID"].DefaultValue= GrillaPedidos.DataKeys[indice].Values["ID_PEDIDO"].ToString();
                DataView dv = (DataView)SqlDetallePedido.Select(DataSourceSelectArguments.Empty);
                DataTable dt = dv.ToTable();

                foreach (DataRow dr in dt.Rows) 
                {
                    resultado = sn.VerificarElStock(int.Parse(dr["IdProd"].ToString()), int.Parse(dr["CANTIDAD"].ToString()));
                    if (resultado!=0) 
                    { 
                        haystock = false;
                    }
                }

                if (haystock)
                {
                    //string id = Session["IdPedido"].ToString();
                    SqlPedidosDelCliente.DeleteParameters["idPed"].DefaultValue = GrillaPedidos.DataKeys[indice].Values["ID_PEDIDO"].ToString();
                    SqlPedidosDelCliente.DeleteParameters["visible"].DefaultValue = "1";
                    SqlPedidosDelCliente.Delete();

                    SqlPedidosDelCliente.UpdateParameters["idPed"].DefaultValue = GrillaPedidos.DataKeys[indice].Values["ID_PEDIDO"].ToString();
                    SqlPedidosDelCliente.UpdateParameters["idEstado"].DefaultValue = "1";
                    SqlPedidosDelCliente.Update();


                    foreach (DataRow dr in dt.Rows)
                    {
                        string idStock = dr["ID_STOCK"].ToString();

                        SqlStock.DeleteParameters["idProd"].DefaultValue = dr["IdProd"].ToString();
                        SqlStock.DeleteParameters["cantPed"].DefaultValue = dr["CANTIDAD"].ToString();
                        SqlStock.DeleteParameters["idStock"].DefaultValue = idStock;
                        SqlStock.Delete();
                    }


                    GrillaPedidos.DataSource = null;
                    GrillaPedidos.DataBind();
                    CargarPedidos();
                    string mensaje = "Se recupero el pedido con exito";
                    MostrarAlerta(mensaje, NotificationType.success);
                }
                else 
                {

                    string mensaje = "No cuentan con stock suficiente como para recuperar el pedido, aumente el stock para poder recuperarlo.";

                    MostrarAlerta(mensaje, NotificationType.error);

                }
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al recuperar el pedido: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        protected void GrillaPedidos_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            if (e.CommandName == "Recuperar")
            {

                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow fila = GrillaPedidos.Rows[index];
                string estado = GrillaPedidos.DataKeys[index].Values["DESCRIPCION_ESTADO_PEDIDO"].ToString();

                if (estado.Equals("Cancelado"))
                {
                    Session["Indice"] = index;
                    string mensaje = "¿Está seguro de querer recuperar el pedido" + GrillaPedidos.DataKeys[index].Values["ID_PEDIDO"].ToString() + "?";
                    AlertaRecuperar(mensaje, NotificationType.warning);
                }
                else 
                {
                    string mensaje = "Para recuperar un pedido que esté relacionado a una venta, debe de recuperar dicha venta" +
                        " para que el pedido se muestre automáticamente";
                    MostrarAlerta(mensaje, NotificationType.info);
                }
            }

            if (e.CommandName == "Ver")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow fila = GrillaPedidos.Rows[index];


                try
                {
                    Response.Redirect($"~/PantallaPedido/VerPedido.aspx?" +
                        $"IdPedido={GrillaPedidos.DataKeys[index].Values["ID_PEDIDO"].ToString()}" +
                        $"&IdCliente={GrillaPedidos.DataKeys[index].Values["ID_CLIENTE"].ToString()}" +
                        $"&Fecha={GrillaPedidos.DataKeys[index].Values["FECHA_PEDIDO"].ToString()}" +
                        $"&Cliente={GrillaPedidos.DataKeys[index].Values["NOM_CLIENTE"].ToString()}" +
                        $"&Rs={GrillaPedidos.DataKeys[index].Values["RAZON_SOCIAL"].ToString()}" +
                        $"&Ambito={GrillaPedidos.DataKeys[index].Values["priv_pub"].ToString()}" +
                        $"&Total={GrillaPedidos.DataKeys[index].Values["TOTAL"].ToString()}" +
                        $"&Descripcion={GrillaPedidos.DataKeys[index].Values["ID_CLIENTE"].ToString()}");
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al abrir la ventana de modificacion: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }

            }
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
                lblId.Text = "";
                CargarClientes();
                UpdatePanel2.Update();
            }
        }
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            BuscarCliente();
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
                    GrillaClientes.DataSource = SqlDataSource1;
                    GrillaClientes.DataBind();  // Enlazar los datos
                    UpdatePanel2.Update();
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al cambiar de página en la tabla clientes: " + ex.Message;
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
    }
}