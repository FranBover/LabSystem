using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Runtime.Remoting.Messaging;
using CapaEntidades;
using System.Reflection;
using static LabSystemPP3.Notificacion.Enum;
using System.Web.Services.Description;
using CapaNegocios;

namespace LabSystemPP3.PantallaPedido
{
    public partial class PedidoVentaModificar : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ConfirmacionDeOpciones();
            CrearDetalleProd();
            if (!IsPostBack)
            {
                CargarDatos();
                cargarProductos();
                CrearTablaParaBorrar();
            }
            CargarGrillaPedidos();
        }

        private void CargarDatos()
        {
            try
            {
                lblIdPedido.Text = Request.QueryString["IdPedido"];
                lblNomCli.Text = Request.QueryString["Cliente"];
                lblAmbito.Text = Request.QueryString["Ambito"];
                lblIdCli.Text = Request.QueryString["IdCliente"];

                string fecha = Request.QueryString["Fecha"];
                DateTime.TryParse(fecha, out var date);
                lblFecha.Text = date.ToString("dd/MM/yyyy");
                lblRs.Text = Request.QueryString["Rs"];
                lblTotProd.Text = Request.QueryString["Total"];
                tbDesc.Text = Request.QueryString["Descripcion"];
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cargar los datos: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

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

        private void AlertaRegistrado(string mensaje, NotificationType tipo)
        {

            string script = $@"
                Swal.fire({{
                title: '{mensaje}',
                icon: '{tipo.ToString().ToLower()}',
                confirmButtonText: 'Aceptar',
                confirmButtonColor: '#3085d6',  // Color del botón de confirmar
                denyButtonColor: '#d33'         // Color del botón de negar (Deny)
                }}).then((result) => {{
                if (result.isConfirmed) {{
                    __doPostBack('UpdatePanel4', 'Aceptar'); // Enviar al servidor
                }} else if (result.isDenied) {{
                }}
                }});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "cancelarAlerta", script, true);
        }

        private void ConfirmacionDeOpciones()
        {
            string target = Request.Form["__EVENTTARGET"];
            string argument = Request.Form["__EVENTARGUMENT"];

            if (target == "UpdatePanel4") // Asegúrate de que coincida con el UpdatePanel
            {
                if (argument == "Aceptar")
                {
                    Response.Redirect("~/PantallaPedido/ListadoPedidos.aspx");
                }
            }

        }


        //se cargan los datos de los productos para la venta en el session GrillaProductos 
        private void cargarProductos()
        {
            string ambito = "";
            if (lblAmbito.Text.Equals("Publico"))
            {
                ambito = "1";
            }
            else { ambito = "0"; }

            try
            {

                DataTable dtProd = new DataTable();
                dtProd.Columns.Add("ID_PRODUCTO");
                dtProd.Columns.Add("ID_PROV");
                dtProd.Columns.Add("NOMBRE_PROV");
                dtProd.Columns.Add("PRECIO_COMPRA");
                dtProd.Columns.Add("IdEstado");
                dtProd.Columns.Add("ID_TIPO");
                dtProd.Columns.Add("ID_STOCK");
                dtProd.Columns.Add("COD_PROD");
                dtProd.Columns.Add("DESCRIPCION");
                dtProd.Columns.Add("DESC");
                dtProd.Columns.Add("FECHA_INGRESO");
                dtProd.Columns.Add("FECHA_VTO");
                dtProd.Columns.Add("LOTE");
                dtProd.Columns.Add("DescEstado");
                dtProd.Columns.Add("CANTIDAD");
                dtProd.Columns.Add("CANTIDAD_MIN");
                dtProd.Columns.Add("precio");

                SqldsProductosYPedido.SelectParameters["ambito"].DefaultValue = ambito;
                this.SqldsProductosYPedido.DataSourceMode = SqlDataSourceMode.DataReader;
                SqlDataReader reader;
                reader = (SqlDataReader)this.SqldsProductosYPedido.Select(DataSourceSelectArguments.Empty);

                while (reader.Read())
                {
                    DataRow row = dtProd.NewRow();
                    row["ID_PRODUCTO"] = reader["ID_PRODUCTO"];
                    row["ID_PROV"] = reader["ID_PROV"];
                    row["NOMBRE_PROV"] = reader["NOMBRE_PROV"];
                    row["PRECIO_COMPRA"] = reader["PRECIO_COMPRA"];
                    row["IdEstado"] = reader["IdEstado"];
                    row["ID_TIPO"] = reader["ID_TIPO"];
                    row["ID_STOCK"] = reader["ID_STOCK"];
                    row["COD_PROD"] = reader["COD_PROD"];
                    row["DESCRIPCION"] = reader["DESCRIPCION"];
                    row["DESC"] = reader["DESC"];
                    // Manejo de FECHA_INGRESO
                    if (reader["FECHA_INGRESO"] != DBNull.Value &&
                        DateTime.TryParse(reader["FECHA_INGRESO"].ToString(), out DateTime fechaIngreso))
                    {
                        row["FECHA_INGRESO"] = fechaIngreso.ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        row["FECHA_INGRESO"] = string.Empty; // O el valor por defecto que desees
                    }

                    // Manejo de FECHA_VTO
                    if (reader["FECHA_VTO"] != DBNull.Value &&
                        DateTime.TryParse(reader["FECHA_VTO"].ToString(), out DateTime fechaVto))
                    {
                        row["FECHA_VTO"] = fechaVto.ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        row["FECHA_VTO"] = string.Empty; // O el valor por defecto que desees
                    }
                    row["LOTE"] = reader["LOTE"];
                    row["DescEstado"] = reader["DescEstado"];
                    row["CANTIDAD"] = reader["CANTIDAD"];
                    row["CANTIDAD_MIN"] = reader["CANTIDAD_MIN"];
                    row["precio"] = reader["precio"];
                    dtProd.Rows.Add(row);
                }

                Session["GrillaProductos"] = dtProd;


                GrillaProductos.DataSource = dtProd;
                GrillaProductos.DataBind();
                UpdatePanel1.Update();
                lblNomCli.Text = Request.QueryString["Cliente"];
                string viatico = Request.QueryString["Viatico"];
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cargar los productos: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        private void CargarGrillaPedidos()
        {
            if (Session["Pedidos"] != null)
            {
                DataTable dtp = (DataTable)Session["Pedidos"];
                GrillaProductoPedido.DataSource = dtp;
                GrillaProductoPedido.DataBind();
                Button2.Enabled = true;

                Decimal total = 0;
                foreach (DataRow fila in dtp.Rows)
                {
                    total += Decimal.Parse(fila["SubTotal"].ToString());
                }
                lblTotProd.Text = total.ToString();

            }
        }

        //se cargan los datos de los detalles del pedido del cliente en el session Pedidos
        private void CrearDetalleProd()
        {
            try
            {
                if (Session["Pedidos"] == null)
                {
                    SqlDetalle.SelectParameters["ID"].DefaultValue = Request.QueryString["IdPedido"];
                    SqlDetalle.DataSourceMode = SqlDataSourceMode.DataReader;
                    SqlDataReader reader;

                    reader = (SqlDataReader)SqlDetalle.Select(DataSourceSelectArguments.Empty);
                    DataTable dt = new DataTable();
                    dt.Columns.Add("IdDetalle");
                    dt.Columns.Add("IdProd");
                    dt.Columns.Add("ID_STOCK");
                    dt.Columns.Add("COD_PROD");
                    dt.Columns.Add("DESCRIPCION");
                    dt.Columns.Add("precio");
                    dt.Columns.Add("CANTIDAD");
                    dt.Columns.Add("SubTotal");

                    while (reader.Read())
                    {
                        DataRow dr = dt.NewRow();
                        dr["IdDetalle"] = reader["ID_DETALLE_PEDIDO"];
                        dr["IdProd"] = reader["IdProd"];
                        dr["COD_PROD"] = reader["COD_PROD"];
                        dr["ID_Stock"] = reader["ID_STOCK"];
                        dr["DESCRIPCION"] = reader["DESCRIPCION"];
                        dr["precio"] = reader["precio"];
                        dr["CANTIDAD"] = reader["CANTIDAD"];
                        dr["SubTotal"] = reader["SubTotal"];

                        dt.Rows.Add(dr);

                    }
                    Session["Pedidos"] = dt;


                    GrillaProductoPedido.DataBind();
                    GrillaProductoPedido.Columns[0].Visible = true;
                    GrillaProductoPedido.Columns[1].Visible = true;
                    GrillaProductoPedido.Columns[2].Visible = true;
                    GrillaProductoPedido.DataSource = dt;
                    GrillaProductoPedido.DataBind();
                    GrillaProductoPedido.Columns[0].Visible = false;
                    GrillaProductoPedido.Columns[1].Visible = false;
                    GrillaProductoPedido.Columns[2].Visible = false;
                    GrillaProductoPedido.AllowPaging = true;
                }
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cargar los productos a vender: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        //se crea un session que va a guardar los detalles que se van a eliminar cuando se modifique el pedido

        private void CrearTablaParaBorrar()
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("IdDetalle");
                dt.Columns.Add("IdProd");
                dt.Columns.Add("ID_STOCK");
                dt.Columns.Add("CANTIDAD");

                Session["TablaParaBorrar"] = dt;
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }


        protected void GrillaProductoPedido_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void GrillaProductoPedido_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            // Obtener los DataTables desde la sesión
            DataTable dtPedidos = Session["Pedidos"] as DataTable;
            DataTable dtListadoProd = Session["ListaProductos"] as DataTable;



            if (dtPedidos != null /*&& dtListadoProd != null*/)
            {
                try
                {
                    int indice = (GrillaProductoPedido.PageSize * GrillaProductoPedido.PageIndex) + e.RowIndex;
                    // Obtener la ID del producto que se está eliminando
                    string idProductoEliminar = dtPedidos.Rows[indice]["IdProd"].ToString();
                    int cantidadDevolver = int.Parse(dtPedidos.Rows[indice]["CANTIDAD"].ToString());

                    // Buscar la fila correspondiente en el DataTable original (ListaProductos)
                    /* DataRow filaProducto = dtListadoProd.AsEnumerable()
                         .FirstOrDefault(row => row["ID_PRODUCTO"].ToString() == idProductoEliminar);

                     if (filaProducto != null)
                     {
                         // Actualizar la cantidad en ListaProductos
                         int cantidadActual = int.Parse(filaProducto["CANTIDAD"].ToString());
                         filaProducto["CANTIDAD"] = (cantidadActual + cantidadDevolver).ToString();

                         // Volver a enlazar GrillaProductos con ListaProductos
                         GrillaProductos.DataSource = dtListadoProd;
                         GrillaProductos.DataBind();
                     }*/

                    SqlStock.UpdateParameters["idProd"].DefaultValue = idProductoEliminar;
                    SqlStock.UpdateParameters["cantPed"].DefaultValue = cantidadDevolver.ToString();
                    SqlStock.UpdateParameters["idStock"].DefaultValue = dtPedidos.Rows[indice]["ID_STOCK"].ToString();
                    SqlStock.Update();

                    // Calcular el nuevo total

                    decimal subtotalEliminar = decimal.Parse(dtPedidos.Rows[indice]["SubTotal"].ToString());
                    decimal totalActual = decimal.Parse(lblTotProd.Text);
                    lblTotProd.Text = (totalActual - subtotalEliminar).ToString();

                    // Eliminar la fila del DataTable de Pedidos
                    int idDetalle = int.Parse(dtPedidos.Rows[indice]["IdDetalle"].ToString());
                    if (idDetalle != 0)
                    {
                        SqlDetalle.DeleteParameters["ID"].DefaultValue = idDetalle.ToString();
                        SqlDetalle.Delete();
                    }

                    dtPedidos.Rows[indice].Delete();

                    // Volver a enlazar GrillaProductoPedido con el DataTable actualizado
                    GrillaProductoPedido.DataSource = dtPedidos;
                    GrillaProductoPedido.DataBind();

                    // Guardar los DataTables actualizados en la sesión
                    Session["Pedidos"] = dtPedidos;
                    //Session["ListaProductos"] = dtListadoProd;

                    // Actualizar los UpdatePanels
                    cargarProductos();
                    udpLblTotalProd.Update();
                    UpdatePanel2.Update();
                    UpdatePanel1.Update();

                    if (dtPedidos.Rows.Count <= 0) { Session["Pedidos"] = null; }
                }
                catch (Exception ex)
                {

                    string mensaje = "Ocurrió un error al borrar el producto seleccionado: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
        }

        protected void GrillaProductos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "Select")
            {
                try
                {

                    IndiceGrillaProducto.Text = index.ToString();
                    lblNomProd.Text = GrillaProductos.DataKeys[index].Values["DESCRIPCION"].ToString();
                    tbCantidad.Enabled = true;
                    Button1.Enabled = true;
                    UpdatePanel2.Update();
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al seleccionar el productos: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
        }


        private void Descontar()
        {
            try
            {
                int indiceRelativo = int.Parse(IndiceGrillaProducto.Text); // Índice relativo en la página actual
                int indiceGlobal = (GrillaProductos.PageIndex * GrillaProductos.PageSize) + indiceRelativo; // Índice global en el DataTable


                int totalProducto = int.Parse(GrillaProductos.DataKeys[indiceGlobal].Values["CANTIDAD"].ToString());
                int totalAPedir = int.Parse(tbCantidad.Text);

                StockNegocio sn = new StockNegocio();
                bool haystock = true;
                int resultadoST = sn.VerificarElStock(int.Parse(GrillaProductos.DataKeys[indiceRelativo].Values["ID_PRODUCTO"].ToString()), totalAPedir);
                if (resultadoST != 0)
                {
                    haystock = false;
                }

                if (!lblNomProd.Text.Equals("") && !tbCantidad.Text.Equals("0") && haystock && totalAPedir > 0)
                {
                    bool nuevoProducto = true;
                    Decimal total = 0;
                    string id = GrillaProductos.DataKeys[indiceRelativo].Values["ID_PRODUCTO"].ToString();
                    string precio = GrillaProductos.DataKeys[indiceRelativo].Values["precio"].ToString();

                    for (int i = 0; i < ((DataTable)Session["Pedidos"]).Rows.Count; i++)
                    {
                        DataTable dt = (DataTable)Session["Pedidos"];
                        if (dt.Rows[i]["IdProd"].ToString().Equals(id))
                        {
                            SqlStock.DeleteParameters["idProd"].DefaultValue = id;
                            SqlStock.DeleteParameters["cantPed"].DefaultValue = totalAPedir.ToString();
                            SqlStock.DeleteParameters["idStock"].DefaultValue = GrillaProductos.DataKeys[indiceRelativo].Values["ID_STOCK"].ToString();
                            SqlStock.Delete();
                            int cantidadVieja = int.Parse(dt.Rows[i]["CANTIDAD"].ToString());
                            int cantidadNueva = totalAPedir;
                            int resultado = cantidadVieja + cantidadNueva;


                            dt.Rows[i]["CANTIDAD"] = resultado.ToString();

                            Decimal precioProducto = Decimal.Parse(precio);
                            Decimal subtotalNuevo = precioProducto * resultado;
                            dt.Rows[i]["SubTotal"] = subtotalNuevo.ToString();

                            Session["Pedidos"] = dt;

                            GrillaProductoPedido.DataSource = dt;

                            int paginaActual = GrillaProductoPedido.PageIndex;
                            GrillaProductoPedido.PageIndex = paginaActual;
                            GrillaProductoPedido.DataBind();

                            nuevoProducto = false;
                            break;
                        }
                    }

                    if (nuevoProducto)
                    {


                        string nombre = GrillaProductos.DataKeys[indiceRelativo].Values["DESCRIPCION"].ToString();
                        string codigo = GrillaProductos.DataKeys[indiceRelativo].Values["COD_PROD"].ToString();
                        string cantidad = tbCantidad.Text;
                        string stock = GrillaProductos.DataKeys[indiceRelativo].Values["ID_STOCK"].ToString();

                        SqlStock.DeleteParameters["idProd"].DefaultValue = id;
                        SqlStock.DeleteParameters["cantPed"].DefaultValue = totalAPedir.ToString();
                        SqlStock.DeleteParameters["idStock"].DefaultValue = stock;
                        SqlStock.Delete();
                        Decimal DPrecio = Decimal.Parse(precio);
                        int ICantidad = int.Parse(cantidad);

                        Decimal subtotal = DPrecio * ICantidad;

                        DataTable dt = (DataTable)Session["Pedidos"];

                        DataRow dr = dt.NewRow();
                        dr["IdDetalle"] = 0;
                        dr["IdProd"] = id;
                        dr["ID_STOCK"] = stock;
                        dr["COD_PROD"] = codigo;
                        dr["DESCRIPCION"] = nombre;
                        dr["precio"] = DPrecio;
                        dr["CANTIDAD"] = cantidad;
                        dr["SubTotal"] = subtotal;

                        dt.Rows.Add(dr);
                        Session["Pedidos"] = dt;

                        GrillaProductoPedido.DataSource = dt;
                        int paginaActual = GrillaProductoPedido.PageIndex;
                        GrillaProductoPedido.PageIndex = paginaActual;
                        GrillaProductoPedido.DataBind();
                    }

                    DataTable dtp = (DataTable)Session["Pedidos"];

                    foreach (DataRow fila in dtp.Rows)
                    {
                        total += Decimal.Parse(fila["SubTotal"].ToString());
                    }
                    lblTotProd.Text = total.ToString();

                    cargarProductos();
                    tbCantidad.Text = "0";
                    UpdatePanel3.Update();
                    lblNomProd.Text = string.Empty;
                    tbCantidad.Text = "0";
                    tbCantidad.Enabled = false;
                    Button1.Enabled = false;
                    Button2.Enabled = true;
                    //udpInsertarPedido.Update();
                    UpdatePanel1.Update();
                    udpLblTotalProd.Update();

                }
                else if (haystock == false)
                {
                    cargarProductos();
                    string mensaje = "La cantidad de " + totalAPedir + " productos seleccionados, supera a la cantidad en stock disponible ";
                    MostrarAlerta(mensaje, NotificationType.warning);
                }
                else if (totalAPedir <= 0)
                {
                    string mensaje = "La cantidad de productos seleccionados, debe ser mayor a 0 ";
                    tbCantidad.Text = "0";
                    MostrarAlerta(mensaje, NotificationType.warning);
                }
            }
            catch (Exception ex)
            {
                string sanitizedMessage = System.Web.HttpUtility.JavaScriptStringEncode(ex.Message);
                string mensaje = "Ocurrió un error al seleccionar un producto: " + sanitizedMessage;
                MostrarAlerta(mensaje, NotificationType.error);
            }

        }


        protected void Button1_Click(object sender, EventArgs e)
        {
            Descontar();
        }


        protected void CustomValidator1_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (int.Parse(tbCantidad.Text) > 0 || !tbCantidad.Enabled && int.Parse(tbCantidad.Text) == 0)
            {
                args.IsValid = true;
            }
            else { args.IsValid = false; }
        }

        private void Modificar()
        {
            try
            {

                DataTable dtp = (DataTable)Session["GrillaProductos"];
                SqldsProductosYPedido.UpdateParameters["idPed"].DefaultValue = lblIdPedido.Text;
                SqldsProductosYPedido.UpdateParameters["desc"].DefaultValue = tbDesc.Text;
                SqldsProductosYPedido.UpdateParameters["total"].DefaultValue = lblTotProd.Text;
                SqldsProductosYPedido.Update();



                DataTable pp = (DataTable)Session["Pedidos"];
                //se cargan los detalles nuevos
                foreach (DataRow fila in pp.Rows)
                {
                    if (fila["IdDetalle"].ToString().Equals("0"))
                    {
                        SqlDetalle.InsertParameters["ID_PEDIDO"].DefaultValue = lblIdPedido.Text;
                        SqlDetalle.InsertParameters["idProd"].DefaultValue = fila["IdProd"].ToString();
                        SqlDetalle.InsertParameters["cod"].DefaultValue = fila["COD_PROD"].ToString();
                        SqlDetalle.InsertParameters["nombre"].DefaultValue = fila["DESCRIPCION"].ToString();
                        SqlDetalle.InsertParameters["precio"].DefaultValue = fila["precio"].ToString();
                        SqlDetalle.InsertParameters["CANTIDAD"].DefaultValue = fila["CANTIDAD"].ToString();
                        SqlDetalle.InsertParameters["subTotal"].DefaultValue = fila["SubTotal"].ToString();
                        SqlDetalle.Insert();

                    }
                    else
                    {
                        SqlDetalle.UpdateParameters["idPedido"].DefaultValue = lblIdPedido.Text;
                        SqlDetalle.UpdateParameters["idDetalle"].DefaultValue = fila["IdDetalle"].ToString();
                        SqlDetalle.UpdateParameters["Cantidad"].DefaultValue = fila["CANTIDAD"].ToString();
                        SqlDetalle.UpdateParameters["subtotal"].DefaultValue = fila["SubTotal"].ToString();
                        SqlDetalle.Update();

                    }

                }

                Session.Remove("Pedidos");
                Session.Remove("GrillaProductos");
                string mensaje = "Se modifico el pedido exitosamente";
                AlertaRegistrado(mensaje, NotificationType.success);

            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al modificar el pedido de venta: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            if (GrillaProductoPedido.Rows.Count > 0)
            {
                Modificar();
            }
            else
            {
                string mensaje = "Seleccione los productos que seran vendidos";
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        protected void GrillaProductos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GrillaProductos.PageIndex = e.NewPageIndex;
            if (txtBuscar.Text.Equals(""))
            {
                cargarProductos();
            }
            else
            {
                if (RbBuscDesc.Checked)
                {
                    BuscarPorDesc();
                }
                else { BuscarPorCod(); }
            }
        }

        protected void GrillaProductoPedido_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                GrillaProductoPedido.PageIndex = e.NewPageIndex;

                // Recupera los datos de la sesión y los vuelve a enlazar
                DataTable dtPedidos = Session["Pedidos"] as DataTable;
                if (dtPedidos != null)
                {
                    GrillaProductoPedido.DataSource = dtPedidos;
                    GrillaProductoPedido.DataBind();
                }
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cambiar de página en la tabla productos seleccionados: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        private void BuscarPorDesc()
        {
            try
            {
                string ambito = "";
                if (lblAmbito.Text.Equals("Publico"))
                {
                    ambito = "1";
                }
                else { ambito = "0"; }
                SqlBuscarproductoNom.SelectParameters["nom"].DefaultValue = txtBuscar.Text;
                SqlBuscarproductoNom.SelectParameters["ambito"].DefaultValue = ambito;
                GrillaProductos.DataSource = SqlBuscarproductoNom;
                GrillaProductos.DataBind();
                UpdatePanel1.Update();
            }
            catch (Exception ex)
            {
                string sanitizedMessage = System.Web.HttpUtility.JavaScriptStringEncode(ex.Message);
                string mensaje = "Ocurrió un error al buscar el producto por su nombre: " + sanitizedMessage;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        private void BuscarPorCod()
        {
            try
            {
                string ambito = "";
                if (lblAmbito.Text.Equals("Publico"))
                {
                    ambito = "1";
                }
                else { ambito = "0"; }
                SqlBuscarproductoCod.SelectParameters["cod"].DefaultValue = txtBuscar.Text;
                SqlBuscarproductoCod.SelectParameters["ambito"].DefaultValue = ambito;
                GrillaProductos.DataSource = SqlBuscarproductoCod;
                GrillaProductos.DataBind();
                UpdatePanel1.Update();
            }
            catch (Exception ex)
            {
                string sanitizedMessage = System.Web.HttpUtility.JavaScriptStringEncode(ex.Message);
                string mensaje = "Ocurrió un error al buscar el producto por su codigo: " + sanitizedMessage;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtBuscar.Text.Equals(""))
            {
                cargarProductos();
            }
            else
            {
                if (RbBuscDesc.Checked)
                {
                    BuscarPorDesc();
                }
                else { BuscarPorCod(); }
            }
        }

    }
}