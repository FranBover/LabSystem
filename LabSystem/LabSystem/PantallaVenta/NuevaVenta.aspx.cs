using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Security.Policy;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaEntidades;
using CapaNegocios;
using static System.Net.WebRequestMethods;
using static LabSystemPP3.Notificacion.Enum;

namespace LabSystemPP3.Venta
{
    public partial class NuevaVenta : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ConfirmacionDeOpciones();
            LblResOpe("");
            if (!IsPostBack)
            {
                CargarDatos();
            }
        }

        private void CargarDatos()
        {
            try
            {
                lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");
                lblIdPed.Text = Request.QueryString["IdPedido"];
                lblIdCli.Text = Request.QueryString["IdCliente"];
                lblNom.Text = Request.QueryString["Cliente"];
                lblRs.Text = Request.QueryString["Rs"];
                lblAmbito.Text = Request.QueryString["Ambito"];

                lblTotalPedido.Text = Request.QueryString["Total"];
                lblDesc.Text = Request.QueryString["Descripcion"];

                lblTotal.Text = lblTotalPedido.Text;
                lblMostrarTotalPedido.Text = lblTotalPedido.Text;
                udpLblTotal.Update();
                SqlProductos.SelectParameters["ID"].DefaultValue = lblIdPed.Text;
                GrillaProductos.DataBind();
                DataTable dt = new DataTable();
                dt.Columns.Add("Url");
                dt.Columns.Add("NombreFactura");
                dt.Columns.Add("Ver");
                Session["Facturas"] = dt;

                DataTable dtMedioPago = new DataTable();
                dtMedioPago.Columns.Add("ID_PAGO");
                dtMedioPago.Columns.Add("DESC_MP");
                GrillaMedioPago.DataSource = dtMedioPago;
                GrillaMedioPago.DataBind();
                Session["MedioPago"] = dtMedioPago;

            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cargar los datos del pedido de venta: " + ex.Message;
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


        private void LblResOpe(string mensaje)
        {
            lblResultadoOperacion.Text = mensaje;
            updpLblResOpe.Update();
        }

        protected void CbFecha_CheckedChanged(object sender, EventArgs e)
        {
            if (CbFecha.Checked)
            {
                TbFecha.Text = DateTime.Now.ToString("yyyy-MM-dd");
                TbFecha.Visible = true;
            }
            else { TbFecha.Visible = false; }
        }

        protected void CBviatico_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (CBviatico.Checked)
                {
                    TbViatico.Enabled = true;
                    btnSumar.Enabled = true;
                }
                else
                {
                    TbViatico.Enabled = false;
                    btnSumar.Enabled = false;
                    Decimal Total = Decimal.Parse(lblTotal.Text) - Decimal.Parse(LblViatico.Text);
                    lblTotal.Text = Total.ToString();
                    LblViatico.Text = "0";
                    TbViatico.Text = "0";
                    udpPrecioViatico.Update();
                    CalcularTotal();
                }
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al seleccionar el viatico: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        protected void btnSumar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!TbViatico.Text.Equals("0"))
                {
                    Decimal Total = Decimal.Parse(TbViatico.Text);
                    LblViatico.Text = Total.ToString();

                }
                else
                {
                    LblViatico.Text = "0";
                }
                CalcularTotal();
                udpPrecioViatico.Update();
                udpLblTotal.Update();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al sumar el precio del viatico: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        protected void CBinstalacion_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (CBinstalacion.Checked)
                {
                    TbInstalacion.Enabled = true;
                    btnSumarInstalacion.Enabled = true;
                    CBviatico.Enabled = true;
                    udpCBViatico.Update();
                }
                else
                {
                    TbInstalacion.Enabled = false;
                    btnSumarInstalacion.Enabled = false;
                    CBviatico.Enabled = false;
                    udpCBViatico.Update();
                    Decimal Total = Decimal.Parse(lblTotal.Text) - Decimal.Parse(LblInstalacion.Text);
                    lblTotal.Text = Total.ToString();
                    LblInstalacion.Text = "0";
                    TbInstalacion.Text = "0";
                    udpPrecioInstalacion.Update();
                    CalcularTotal();
                }
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al seleccionar la instalacion: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        protected void btnInstalacion_Click(object sender, EventArgs e)
        {
            try
            {
                if (!TbInstalacion.Text.Equals("0"))
                {
                    Decimal Total = Decimal.Parse(TbInstalacion.Text);
                    LblInstalacion.Text = Total.ToString();

                }
                else
                {
                    LblInstalacion.Text = "0";
                }
                CalcularTotal();
                udpPrecioInstalacion.Update();
                udpLblTotal.Update();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al sumar el precio de instalacion: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        protected void cbIva_CheckedChanged(object sender, EventArgs e)
        {
            if (cbIva.Checked)
            {
                btnIva.Enabled = true;
                TbIva.Enabled = true;
            }
            else
            {
                btnIva.Enabled = false;
                TbIva.Enabled = false;
                lblIva.Text = "0";
                TbIva.Text = "0";
                UdpIva.Update();
                UpdPrecioIva.Update();
                CalcularTotal();
            }
        }

        protected void btnIva_Click(object sender, EventArgs e)
        {
            try
            {
                if (!TbIva.Text.Equals("0"))
                {

                    Decimal total = Decimal.Parse(lblMostrarTotalPedido.Text);
                    Decimal porcentaje = Decimal.Parse(TbIva.Text) / 100;

                    Decimal montoIVA = total * porcentaje;
                    Decimal redondeado = Math.Round(montoIVA, 2);

                    lblIva.Text = redondeado.ToString();
                    UdpIva.Update();
                    UpdPrecioIva.Update();


                }
                else
                {
                    lblIva.Text = "0";
                    UpdPrecioIva.Update();
                }
                CalcularTotal();
                //udpLblTotal.Update();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al sumar el precio: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        private void CalcularTotal()
        {
            try
            {
                Decimal iva = Decimal.Parse(lblIva.Text);

                Decimal viatico = Decimal.Parse(LblViatico.Text);
                Decimal instalacion = Decimal.Parse(LblInstalacion.Text);

                Decimal productos = Decimal.Parse(lblTotalPedido.Text);
                Decimal resultado = productos + instalacion + viatico + iva;

                lblTotal.Text = resultado.ToString();
                udpLblTotal.Update();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al calcular el total: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        protected void btnSubirFacturas_Click(object sender, EventArgs e)
        {
            if (FileUpload1.HasFile && FileUpload1.PostedFile.ContentType == "application/pdf")
            {
                try
                {
                    // Crear la ruta para la carpeta
                    string fechaSeleccionada = lblFecha.Text;

                    // Convertir la fecha a DateTime
                    DateTime fecha;
                    string f;
                    if (DateTime.TryParse(fechaSeleccionada, out fecha))
                    {
                        f = String.Format("{0:dd-MM-yyyy}", fecha);
                    }
                    else { f = String.Format("{0:dd-MM-yyyy}", DateTime.Today); }

                    string nombreCarpeta = f + " " + lblIdPed.Text + " " + lblNom.Text + " - " + lblRs.Text;
                    string path = Server.MapPath($"~/Facturas de venta/{nombreCarpeta}");

                    // Crear la carpeta si no existe
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    string Url = Server.MapPath($"~/Facturas de venta/{nombreCarpeta}/");
                    string nombre = Path.GetFileName(FileUpload1.FileName);
                    string ruta = Path.Combine(Url + nombre);

                    // Verificar si el archivo ya existe
                    if (System.IO.File.Exists(Url + this.FileUpload1.FileName))
                    {
                        lblFacturaRepetida.Text = "Ya existe un archivo con ese mismo nombre";
                    }
                    else
                    {
                        lblFacturaRepetida.Text = "";
                        FileUpload1.SaveAs(ruta);

                        DataTable dt = (DataTable)Session["Facturas"];

                        DataRow dr = dt.NewRow();
                        dr["Url"] = Url;
                        dr["NombreFactura"] = nombre;
                        dr["Ver"] = $"~/Facturas de venta/{nombreCarpeta}/{nombre}";
                        dt.Rows.Add(dr);

                        Session["Facturas"] = dt;
                        GrillaFacturas.DataSource = Session["Facturas"];
                        GrillaFacturas.DataBind();
                        UpdatePanel1.Update();
                    }
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al seleccionar la factura de la venta: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
        }



        protected void GrillaFacturas_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {

                int index = e.RowIndex;

                // Obtener el DataTable de la sesión
                DataTable dt = (DataTable)Session["Facturas"];

                string nom = GrillaFacturas.DataKeys[index].Values["NombreFactura"].ToString();

                DataRow[] rows = dt.Select($"NombreFactura = '{nom}'");

                if (dt.Rows.Count > 0)
                {
                    string rutaVirtual = rows[0]["Ver"].ToString();
                    string rutaFisica = Server.MapPath(rutaVirtual);

                    if (System.IO.File.Exists(rutaFisica))
                    {
                        System.IO.File.Delete(rutaFisica);
                    }
                    rows[0].Delete();
                    Session["Facturas"] = dt;
                    GrillaFacturas.DataSource = dt;
                    GrillaFacturas.DataBind();
                    UpdatePanel1.Update();
                }
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al eliminar la factura de la venta: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }

        }


        protected void GrillaFacturas_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            if (e.CommandName == "Select")
            {
                try
                {
                    string ruta = e.CommandArgument.ToString();

                    // Abrir el archivo en una nueva pestaña
                    string script = "window.open('" + ResolveUrl(ruta) + "', '_blank');";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenPdf", script, true);
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al ver la factura de la venta: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
        }

        private int CargarFacturas(int idVenta)
        {
            int resultado = 0;
            if (idVenta > 0)
            {
                DataTable dt = (DataTable)Session["Facturas"];
                foreach (DataRow fila in dt.Rows)
                {
                    try
                    {
                        SqlFactura.InsertParameters["id_venta"].DefaultValue = idVenta.ToString();
                        SqlFactura.InsertParameters["ID_CLIENTE"].DefaultValue = lblIdCli.Text;
                        SqlFactura.InsertParameters["url_ubicacion"].DefaultValue = fila["Url"].ToString();
                        SqlFactura.InsertParameters["nombre"].DefaultValue = fila["NombreFactura"].ToString();
                        if (resultado == -2)
                        {
                            //si al menos una de las facuras dio error, ya no se toma el valor del insert
                            SqlFactura.Insert();
                        }
                        else
                        {
                            //caso contrario resultado toa lo obtenido el insert
                            resultado = SqlFactura.Insert();
                        }
                    }
                    catch (Exception ex)
                    {
                        StringBuilder mensaje = new StringBuilder();
                        mensaje.Append("Ocurrió un error al registrar la factura de la venta " + fila["NombreFactura"].ToString() + ": " + ex.Message);
                        mensaje.Append(ex.Message);
                        mensaje.Append("<br>");
                        LblResOpe(mensaje.ToString());
                        if (System.IO.File.Exists("~/PantallaVenta/Facturas de venta/" + fila["NombreFactura"].ToString()))
                        {
                            System.IO.File.Delete("~/PantallaVenta/Facturas de venta/" + fila["NombreFactura"].ToString());
                        }
                        //uso -2 para controlar la exepcion del error
                        resultado = -2;
                    }
                }
            }
            return resultado;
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
                    __doPostBack('UpdatePanel1', 'Aceptar'); // Enviar al servidor
                }} else if (result.isDenied) {{
                }}
                }});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "cancelarAlerta", script, true);
        }

        private void ConfirmacionDeOpciones()
        {
            string target = Request.Form["__EVENTTARGET"];
            string argument = Request.Form["__EVENTARGUMENT"];

            if (target == "UpdatePanel1") // Asegúrate de que coincida con el UpdatePanel
            {
                if (argument == "Aceptar")
                {
                    Response.Redirect("~/PantallaVenta/ListaVentasCliente.aspx");
                }
            }

        }

        private void CargarVenta()
        {
            try
            {
                CalcularTotal();
                Ventas v = new Ventas();
                v.idCliente = int.Parse(lblIdCli.Text);
                v.idped = int.Parse(lblIdPed.Text);
                v.fechaVenta = DateTime.Parse(lblFecha.Text);
                string fechaFormateada = "";
                if (CbFecha.Checked)
                {
                    DateTime fechaP;
                    DateTime.TryParse(TbFecha.Text, out fechaP);
                    fechaFormateada = fechaP.ToString("dd/MM/yyyy");
                    v.fechaPago = DateTime.Parse(fechaFormateada);
                }
                else
                {
                    fechaFormateada = DateTime.Now.ToString("dd/MM/yyyy");
                    v.fechaPago = DateTime.Parse(fechaFormateada);

                }
                if (fechaFormateada.Equals(DateTime.Now.ToString("dd/MM/yyyy")))
                {
                    v.idEstadoven = 2;
                }
                else
                {
                    v.idEstadoven = 1;

                }

                v.fechaConfirmacion = DateTime.Now;
                v.total = Decimal.Parse(lblTotal.Text);
                v.idEmp = int.Parse(ddlEmpleado.SelectedValue);
                v.instalacion = Decimal.Parse(TbInstalacion.Text);
                v.viatico = Decimal.Parse(TbViatico.Text);
                v.IVA = int.Parse(TbIva.Text);
                v.total = Decimal.Parse(lblTotal.Text);
                v.precioIVA = Decimal.Parse(lblIva.Text);

                VentaNegocio vn = new VentaNegocio();
                int idventa = vn.InsertarVenta(v);

                if (idventa > 0)
                {
                    try
                    {
                        
                        int facturas = CargarFacturas(idventa);
                        for (int i = 0; i < GrillaMedioPago.Rows.Count; i++)
                        {
                            SqlInsertarMedioPago.InsertParameters["idVenta"].DefaultValue = idventa.ToString();
                            SqlInsertarMedioPago.InsertParameters["medioPago"].DefaultValue = GrillaMedioPago.DataKeys[i].Values["ID_PAGO"].ToString();
                            SqlInsertarMedioPago.Insert();
                        }
                        if (!CbFecha.Checked)
                        {
                            cargarMPrevntivo(idventa);
                            SqlPedidosDelCliente.UpdateParameters["idPed"].DefaultValue = lblIdPed.Text;
                            SqlPedidosDelCliente.UpdateParameters["idEstado"].DefaultValue = "5";
                            SqlPedidosDelCliente.Update();
                        }
                        else
                        {
                            if (DateTime.TryParse(TbFecha.Text, out DateTime fechaIngresada))
                            {
                                DateTime fechaHoy = DateTime.Today;
                                if (fechaIngresada == fechaHoy)
                                {
                                    cargarMPrevntivo(idventa);
                                    SqlPedidosDelCliente.UpdateParameters["idPed"].DefaultValue = lblIdPed.Text;
                                    SqlPedidosDelCliente.UpdateParameters["idEstado"].DefaultValue = "5";
                                    SqlPedidosDelCliente.Update();
                                }
                                else
                                {
                                    SqlPedidosDelCliente.UpdateParameters["idPed"].DefaultValue = lblIdPed.Text;
                                    SqlPedidosDelCliente.UpdateParameters["idEstado"].DefaultValue = "4";
                                    SqlPedidosDelCliente.Update();
                                }
                            }
                        }
                        string mensaje = "Se registro la venta con éxito";
                        AlertaRegistrado(mensaje, NotificationType.success);
                    }
                    catch (Exception ex)
                    {
                        string mensaje = "Ocurrió un error al registrar la venta: " + ex.Message;
                        MostrarAlerta(mensaje, NotificationType.error);
                    }
                }
                else
                {
                    string mensaje = "No se pudo registrar la venta";
                    MostrarAlerta(mensaje, NotificationType.error);
                }

            }
            catch (ApplicationException ex)
            {
                string mensaje;
                mensaje = "Error: " + ex.Message + "\n";
                if (ex.InnerException != null)
                {
                    mensaje += " Detalles: " + ex.InnerException.Message;
                }
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        /*protected void SqlVenta_Inserted(object sender, SqlDataSourceStatusEventArgs e)
        {
            try
            {
                if (e.AffectedRows > 0)
                {
                    int Id = Convert.ToInt32(e.Command.Parameters["ID_VENTA"].Value);
                    int facturas = CargarFacturas(Id);
                    if (Id > 0)
                    {
                        //si factura es !=0 y !=-2 entonse se cargaron correctamente, o no se agregaron nuevas facturas 
                        if (facturas != 0 && facturas != -2)
                        {
                            string mensaje = "Se registro la venta correctamente";
                            MostrarAlerta(mensaje, NotificationType.success);
                        }
                        else
                        {
                            lblResultadoOperacion.Text += "<br>" + "Se registro la venta";
                            updpLblResOpe.Update();
                        }

                    }


                    if (!CbFecha.Checked)
                    {
                        cargarMPrevntivo(Id);
                        SqlPedidosDelCliente.UpdateParameters["idPed"].DefaultValue = lblIdPed.Text;
                        SqlPedidosDelCliente.UpdateParameters["idEstado"].DefaultValue = "5";
                        SqlPedidosDelCliente.Update();
                    }
                    else
                    {
                        if (DateTime.TryParse(TbFecha.Text, out DateTime fechaIngresada))
                        {
                            DateTime fechaHoy = DateTime.Today;
                            if (fechaIngresada == fechaHoy)
                            {
                                cargarMPrevntivo(Id);
                                SqlPedidosDelCliente.UpdateParameters["idPed"].DefaultValue = lblIdPed.Text;
                                SqlPedidosDelCliente.UpdateParameters["idEstado"].DefaultValue = "5";
                                SqlPedidosDelCliente.Update();
                            }
                            else 
                            {
                                SqlPedidosDelCliente.UpdateParameters["idPed"].DefaultValue = lblIdPed.Text;
                                SqlPedidosDelCliente.UpdateParameters["idEstado"].DefaultValue = "4";
                                SqlPedidosDelCliente.Update();
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al registrar la venta: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }*/

        private void cargarMPrevntivo(int id)
        {
            bool equipo = false;
            for (int i = 0; i < GrillaProductos.Rows.Count; i++)
            {
                if (GrillaProductos.DataKeys[i].Values["ID_TIPO"].ToString().Equals("2"))
                {
                    equipo = true;
                    break;
                }
            }

            if (equipo)
            {
                try
                {
                    SqlPedidoServicio.InsertParameters["idCli"].DefaultValue = lblIdCli.Text;
                    SqlPedidoServicio.InsertParameters["idtipo"].DefaultValue = "4";
                    SqlPedidoServicio.InsertParameters["calle"].DefaultValue = null;
                    SqlPedidoServicio.InsertParameters["altura"].DefaultValue = null;
                    SqlPedidoServicio.InsertParameters["titulo"].DefaultValue = "Venta " + lblFecha.Text;
                    SqlPedidoServicio.InsertParameters["desc"].DefaultValue = null;
                    SqlPedidoServicio.InsertParameters["fechaPed"].DefaultValue = lblFecha.Text;
                    DateTime fechaHoy = DateTime.Now;
                    DateTime fechaCon90Dias = fechaHoy.AddDays(90);
                    SqlPedidoServicio.InsertParameters["fechaSer"].DefaultValue = fechaCon90Dias.ToString();
                    SqlPedidoServicio.InsertParameters["idVenta"].DefaultValue = id.ToString();
                    SqlPedidoServicio.Insert();
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al registrar el servicio preventivo: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
        }

        protected void btnVenta_Click(object sender, EventArgs e)
        {
            if (GrillaMedioPago.Rows.Count > 0)
            {
                CargarVenta();
            }
            else 
            {
                string mensaje = "Seleccione un medio de pago.";
                MostrarAlerta(mensaje, NotificationType.warning);
            }
            
        }

        protected void SqlPedidoServicio_Inserted(object sender, SqlDataSourceStatusEventArgs e)
        {
            if (e.AffectedRows > 0)
            {
                try
                {
                    int Id = Convert.ToInt32(e.Command.Parameters["@IDPedido"].Value);
                    SqlPedidoServicio.SelectParameters["idPedidoVent"].DefaultValue = lblIdPed.Text;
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

        protected void GrillaFacturas_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                GrillaFacturas.PageIndex = e.NewPageIndex;
                DataTable dt = (DataTable)Session["Facturas"];
                GrillaFacturas.DataSource = dt;
                GrillaFacturas.DataBind();
                UpdatePanel1.Update();
            }
            catch (Exception ex)
            {
                string msg = "Ocurrio un error " + ex.Message;
                MostrarAlerta(msg, NotificationType.error);
            }
        }

        protected void GrillaProductos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                GrillaProductos.DataSource = null;
                GrillaProductos.DataSourceID = null;
                GrillaProductos.PageIndex = e.NewPageIndex;
                GrillaProductos.DataSource = SqlProductos;
                GrillaProductos.DataBind();
                UpdatePanel5.Update();
            }
            catch (Exception ex)
            {
                string msg = "Ocurrio un error " + ex.Message;
                MostrarAlerta(msg, NotificationType.error);
            }
        }

        protected void BtnAgregarMedioPago_Click(object sender, EventArgs e)
        {
            try
            {
                bool nuevo = true;
                DataTable dt = (DataTable)Session["MedioPago"];
                foreach (DataRow fila in dt.Rows)
                {
                    if (fila["ID_PAGO"].ToString().Equals(DropDownList1.SelectedValue))
                    {
                        nuevo = false;
                        break;
                    }
                }

                if (nuevo)
                {
                    dt.Rows.Add(DropDownList1.SelectedValue, DropDownList1.SelectedItem);
                    GrillaMedioPago.DataSource = dt;
                    GrillaMedioPago.DataBind();
                    Session["MedioPago"] = dt;
                    UpdatePanel6.Update();
                }
                else
                {
                    string mensaje = "Ingrese otro medio de pago";
                    MostrarAlerta(mensaje, NotificationType.warning);
                }
            }catch(Exception ex) 
            {
                string mensaje = "Ocurrió un error al eliminar el medio de pago: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        protected void GrillaMedioPago_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void GrillaMedioPago_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {

                int index = e.RowIndex;

                // Obtener el DataTable de la sesión
                DataTable dt = (DataTable)Session["MedioPago"];

                string nom = GrillaMedioPago.DataKeys[index].Values["DESC_MP"].ToString();

                DataRow[] rows = dt.Select($"DESC_MP = '{nom}'");

                if (dt.Rows.Count > 0)
                {
                    rows[0].Delete();
                    GrillaMedioPago.DataSource = dt;
                    GrillaMedioPago.DataBind();
                    Session["MedioPago"] = dt;
                    UpdatePanel6.Update();
                }
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al eliminar el medio de pago: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        protected void GrillaMedioPago_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                GrillaMedioPago.PageIndex = e.NewPageIndex;
                DataTable dt = (DataTable)Session["MedioPago"];
                GrillaMedioPago.DataSource = dt;
                GrillaMedioPago.DataBind();
                UpdatePanel6.Update();
            }
            catch (Exception ex)
            {
                string msg = "Ocurrio un error " + ex.Message;
                MostrarAlerta(msg, NotificationType.error);
            }
        }
    }
}