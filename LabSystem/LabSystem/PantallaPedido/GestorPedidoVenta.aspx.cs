using CapaEntidades;
using CapaNegocios;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using static LabSystemPP3.Notificacion.Enum;
using static System.Web.Razor.Parser.SyntaxConstants;

namespace LabSystemPP3.PantallaPedido
{
    public partial class GestorPedido : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ConfirmacionDeOpciones();
            udpEstado("");
            LblResOpe("");
            CrearDtProd();
            if (!IsPostBack)
            {
                lblNomCli.Text = Request.QueryString["NOM_CLIENTE"];
                lblAmbito.Text = Request.QueryString["priv_pub"];
                lblIdCli.Text = Request.QueryString["ID_CLIENTE"];
                lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");
                lblRs.Text = Request.QueryString["Rs"];
                cargarProductos();

                Session["BusquedaProdVent"] = false;
                Session["ViaticoPedido"] = 0;
            }
            CargarGrillaPedidos();
        }

        private void cargarProductos()
        {
            try
            {
                string ambito = "";
                if (lblAmbito.Text.Equals("Publico"))
                {
                    ambito = "1";
                }
                else { ambito = "0"; }

                SqldsProductosYPedido.SelectParameters["ambito"].DefaultValue = ambito;
                GrillaProductos.DataSource = SqldsProductosYPedido;
                GrillaProductos.DataBind();
                UpdatePanel1.Update();

                DataView dv = (DataView)SqldsProductosYPedido.Select(DataSourceSelectArguments.Empty);

                Session["ListaProductos"] = dv.ToTable();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cargar los productos: " + ex.Message;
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
                    __doPostBack('udpInsertarPedido', 'Aceptar'); // Enviar al servidor
                }} else if (result.isDenied) {{
                }}
                }});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "cancelarAlerta", script, true);
        }

        private void ConfirmacionDeOpciones()
        {
            string target = Request.Form["__EVENTTARGET"];
            string argument = Request.Form["__EVENTARGUMENT"];

            if (target == "udpInsertarPedido") // Asegúrate de que coincida con el UpdatePanel
            {
                if (argument == "Aceptar")
                {
                    Response.Redirect("~/PantallaPedido/ListadoPedidos.aspx");
                }
            }

        }
        private void LblResOpe(string mensaje)
        {
            lblResultadoOperacion.Text = mensaje;
            updpLblResOpe.Update();
        }



        protected void GrillaProductos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "Select")
            {
                try
                {

                    //DataTable dt = (DataTable)Session["ListaProductos"];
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

        protected void GrillaProductos_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CargarGrillaPedidos()
        {
            if (Session["Pedidos"] != null)
            {
                DataTable dtp = (DataTable)Session["Pedidos"];
                GrillaProductoPedido.DataSource = dtp;
                GrillaProductoPedido.DataBind();
                BtnInsertpedido.Enabled = true;

                Decimal total = 0;
                foreach (DataRow fila in dtp.Rows)
                {
                    total += Decimal.Parse(fila["SubTotal"].ToString());
                }
                lblTotProd.Text = total.ToString();

            }
        }

        private void CrearDtProd()
        {
            if (Session["Pedidos"] == null)
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("ID");
                dt.Columns.Add("IDStock");
                dt.Columns.Add("COD_PROD");
                dt.Columns.Add("Nombre");
                dt.Columns.Add("Precio");
                dt.Columns.Add("Cantidad");
                dt.Columns.Add("SubTotal");

                Session["Pedidos"] = dt;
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
                        if (dt.Rows[i]["ID"].ToString().Equals(id))
                        {
                            SqlStock.DeleteParameters["idProd"].DefaultValue = id;
                            SqlStock.DeleteParameters["cantPed"].DefaultValue = totalAPedir.ToString();
                            SqlStock.DeleteParameters["idStock"].DefaultValue = GrillaProductos.DataKeys[indiceRelativo].Values["ID_STOCK"].ToString();
                            SqlStock.Delete();
                            int cantidadVieja = int.Parse(dt.Rows[i]["Cantidad"].ToString());
                            int cantidadNueva = totalAPedir;
                            int resultado = cantidadVieja + cantidadNueva;


                            dt.Rows[i]["Cantidad"] = resultado.ToString();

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
                        dr["ID"] = id;
                        dr["IDStock"] = stock;
                        dr["COD_PROD"] = codigo;
                        dr["Nombre"] = nombre;
                        dr["Precio"] = DPrecio;
                        dr["Cantidad"] = cantidad;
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
                    BtnInsertpedido.Enabled = true;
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
                Session["BusquedaProdVent"] = false;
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

        protected void BtnInsertpedido_Click(object sender, EventArgs e)
        {
            if (GrillaProductoPedido.Rows.Count > 0)
            {
                AgregarPedido();
                //Session.Remove("Pedidos");
                GrillaProductoPedido.DataSource = null;
                GrillaProductoPedido.DataSourceID = null;
                GrillaProductoPedido.DataBind();

            }
            else
            {
                string mensaje = "Seleccione los productos que seran vendidos";
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        private void InsertarDetalle(string idPed, string idProd, string cod, string nombre, string precio, string cantidad, string subtotal)
        {
            try
            {
                SqlDetallePedido.InsertParameters["ID_PEDIDO"].DefaultValue = idPed;
                SqlDetallePedido.InsertParameters["idProd"].DefaultValue = idProd;
                SqlDetallePedido.InsertParameters["cod"].DefaultValue = cod;
                SqlDetallePedido.InsertParameters["nombre"].DefaultValue = nombre;
                SqlDetallePedido.InsertParameters["precio"].DefaultValue = precio;
                SqlDetallePedido.InsertParameters["CANTIDAD"].DefaultValue = cantidad;
                SqlDetallePedido.InsertParameters["subTotal"].DefaultValue = subtotal;
                SqlDetallePedido.Insert();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al registrar el detalle del pedido: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }


        private void AgregarPedido()
        {
            try
            {
                SqldsProductosYPedido.InsertParameters["ID_CLIENTE"].DefaultValue = lblIdCli.Text;
                SqldsProductosYPedido.InsertParameters["ID_ESTADO_PEDIDO"].DefaultValue = "1";
                SqldsProductosYPedido.InsertParameters["FECHA_PEDIDO"].DefaultValue = DateTime.Now.Date.ToString();
                SqldsProductosYPedido.InsertParameters["DESCRIPCION"].DefaultValue = tbDesc.Text;
                SqldsProductosYPedido.InsertParameters["total"].DefaultValue = lblTotProd.Text;
                SqldsProductosYPedido.Insert();
                string mensaje = "Se registro el pedido exitosamente";
                AlertaRegistrado(mensaje, NotificationType.success);
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al registrar el pedido pedidos: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }

        }


        protected void SqldsProductosYPedido_Inserted(object sender, SqlDataSourceStatusEventArgs e)
        {

            DataTable dt = (DataTable)Session["Pedidos"];
            int Id = Convert.ToInt32(e.Command.Parameters["@ID_PEDIDO"].Value);
            if (Id != 0)
            {

                foreach (DataRow row in dt.Rows)
                {
                    string idPed = Id.ToString();
                    string idProd = row["ID"].ToString();
                    string cod = row["COD_PROD"].ToString();
                    string nom = row["Nombre"].ToString();
                    string precio = row["Precio"].ToString();
                    string cantidad = row["Cantidad"].ToString();
                    string subtotal = row["SubTotal"].ToString();

                    if (!string.IsNullOrEmpty(idProd) && !string.IsNullOrEmpty(precio) && !string.IsNullOrEmpty(cantidad) && !string.IsNullOrEmpty(subtotal))
                    {

                        InsertarDetalle(idPed, idProd, cod, nom, precio, cantidad, subtotal);
                    }
                }
                Session["Pedidos"] = null;
            }
            try
            {
                lblTotProd.Text = "0";
                BtnInsertpedido.Enabled = false;
                udpLblTotalProd.Update();
                cargarProductos();
                GrillaProductoPedido.DataSource = null;
                GrillaProductoPedido.DataBind();
                UpdatePanel3.Update();
                CrearDtProd();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al limpiar los campos: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        protected void BtnViatico_Click(object sender, EventArgs e)
        {
        }

        protected void CustomValidator1_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (int.Parse(tbCantidad.Text) > 0 || !tbCantidad.Enabled && int.Parse(tbCantidad.Text) == 0)
            {
                args.IsValid = true;
            }
            else { args.IsValid = false; }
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
                    string idProductoEliminar = dtPedidos.Rows[indice]["ID"].ToString();
                    int cantidadDevolver = int.Parse(dtPedidos.Rows[indice]["Cantidad"].ToString());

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
                    SqlStock.UpdateParameters["idStock"].DefaultValue = dtPedidos.Rows[indice]["IDStock"].ToString();
                    SqlStock.Update();

                    // Calcular el nuevo total

                    decimal subtotalEliminar = decimal.Parse(dtPedidos.Rows[indice]["SubTotal"].ToString());
                    decimal totalActual = decimal.Parse(lblTotProd.Text);
                    lblTotProd.Text = (totalActual - subtotalEliminar).ToString();

                    // Eliminar la fila del DataTable de Pedidos
                    Console.WriteLine(dtPedidos.Rows[indice]["Nombre"]);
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
                DataTable dt = (DataTable)Session["Pedidos"];
                GrillaProductoPedido.DataSource = dt;
                GrillaProductoPedido.DataBind();
                UpdatePanel3.Update();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cambiar la página de la tabla productos pedidos: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        private void udpEstado(string mensaje)
        {
            labelresultadoCalculos.Text = mensaje;
            updresultCalculos.Update();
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