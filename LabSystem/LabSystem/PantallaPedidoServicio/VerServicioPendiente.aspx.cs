using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;
using static LabSystemPP3.Notificacion.Enum;

namespace LabSystemPP3.PantallaPedidoServicio
{
    public partial class VerServicioPendiente : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblIDPedido.Text = Request.QueryString["id"];
                string tipo = Request.QueryString["eliminado"];
                if (tipo == null)
                { tipoTitulo.Text = "Ver pedido de servicio pediente"; }
                else { tipoTitulo.Text = "Ver pedido de servicio eliminado"; }
                CargarDatos();

                CrearDtProd();
                CargarProductos();
                CargarEquipos();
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
                confirmButtonColor: '#3085d6',  // Color del botón de confirmar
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

        //metodo para confirmar el borrado
        private void ConfirmacionDeOpciones()
        {
            string target = Request.Form["__EVENTTARGET"];
            string argument = Request.Form["__EVENTARGUMENT"];

            if (target == "UpdatePanel1") // Asegúrate de que coincida con el UpdatePanel
            {
                if (argument == "Borrar")
                {
                    //BorrarProveedor();
                    Session["idProv"] = "0";
                }
                else { Session["idProv"] = "0"; }
            }
        }

        private void CargarEquipos()
        {
            SqlProductosCliente.SelectParameters["idCli"].DefaultValue = lblIdCli.Text;
            UpdatePanel3.Update();
        }
        private void CrearDtProd()
        {
            try
            {
                //data table para listar los equipos
                DataTable dt = new DataTable();
                dt.Columns.Add("ID_DETALLE_PEDIDO");
                dt.Columns.Add("IdProd");
                dt.Columns.Add("codigo");
                dt.Columns.Add("DESCRIPCION");
                dt.Columns.Add("CANTIDAD");

                GrillaSeleccionados.DataSource = dt;
                GrillaSeleccionados.DataBind();
                Session["seleccionPS"] = dt;
                UpdatePanel3.Update();

                DataTable dtBorrar = new DataTable();
                dtBorrar.Columns.Add("ID");
                Session["dtBorrar"] = dtBorrar;
            }catch(Exception ex) 
            { 
                string mensaje= "Ocurrió un error: "+ex.Message;
                MostrarAlerta(mensaje,NotificationType.error);
            }
        }
        private void CargarProductos()
        {
            try
            {
                DataTable dt = (DataTable)Session["seleccionPS"];
                SqlPedidodetalle.SelectParameters["ID"].DefaultValue = lblIDPedido.Text;

                DataView dv = (DataView)SqlPedidodetalle.Select(DataSourceSelectArguments.Empty);


                foreach (DataRowView drv in dv)
                {
                    DataRow row = dt.NewRow();
                    row["ID_DETALLE_PEDIDO"] = drv["ID_DETALLE_PEDIDO"];
                    row["IdProd"] = drv["IdProd"];
                    row["codigo"] = drv["codigo"];
                    row["DESCRIPCION"] = drv["DESCRIPCION"];
                    row["CANTIDAD"] = drv["CANTIDAD"];
                    dt.Rows.Add(row);
                }

                GrillaSeleccionados.DataSource = dt;
                GrillaSeleccionados.DataBind();
                Session["seleccionPS"] = dt;

                UpdatePanel1.Update();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrio un error: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        private void CargarDatos()
        {
            try
            {
                this.SqlPedido.SelectParameters["IDPedido"].DefaultValue = lblIDPedido.Text;
                this.SqlPedido.DataSourceMode = SqlDataSourceMode.DataReader;
                SqlDataReader datos;

                datos = (SqlDataReader)this.SqlPedido.Select(DataSourceSelectArguments.Empty);
                if (datos.Read())
                {
                    lblIdCli.Text = datos["ID_CLIENTE"].ToString();
                    lblFecha.Text = lblFecha.Text + DateTime.Parse(datos["FECHA_PEDIDO"].ToString()).ToString("dd/MM/yyyy");

                    string fechaSeleccionada = datos["FECHA_SERVICIO"].ToString();

                    DateTime fecha;
                    if (DateTime.TryParse(fechaSeleccionada, out fecha))
                    {
                        TbFecha.Text = fecha.ToString("yyyy-MM-dd"); // Formato ISO 8601
                    }
                    else
                    {
                        TbFecha.Text = DateTime.Today.ToString("yyyy-MM-dd"); // Formato ISO 8601
                    }


                    lblNomCli.Text = lblNomCli.Text + datos["NOM_CLIENTE"].ToString();
                    lblRs.Text = lblRs.Text + datos["RAZON_SOCIAL"].ToString();
                    lblTipoServ.Text = datos["ID_TIPO_PEDIDO"].ToString();
                    lblCalle.Text = lblCalle.Text+datos["Calle"].ToString();
                    lblAltura.Text = lblAltura.Text+datos["Altura"].ToString();
                    lblTitulo.Text = "<br/>"+datos["TITULO"].ToString();
                    lblDesc.Text = lblDesc.Text+datos["DESCRIPCION"].ToString();
                    mostrarID.Text = mostrarID.Text + lblIDPedido.Text;
                    tipoPedido.Text = tipoPedido.Text + datos["DESC_TIPO_PEDIDO"].ToString();
                }
                else
                {
                    string mensaje = "No existe un usuario con dicho nombre";
                    MostrarAlerta(mensaje, NotificationType.warning);
                }
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrio un error: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }


        protected void GrillaSeleccionados_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int index = e.RowIndex;
            try
            {
                // Obtener el DataTable desde la sesión
                DataTable dt = (DataTable)Session["seleccionPS"];
                DataTable dtBorrar = (DataTable)Session["dtBorrar"];

                if (dt != null)
                {
                    string idequipoEliminar = GrillaSeleccionados.DataKeys[e.RowIndex]["IdProd"].ToString();
                    DataRow filaABorrar= dt.AsEnumerable().FirstOrDefault(fila => fila["IdProd"].ToString() == idequipoEliminar);
                    if (filaABorrar != null)
                    {
                        DataRow dr = dtBorrar.NewRow();
                        string id= dt.Rows[index]["ID_DETALLE_PEDIDO"].ToString();
                        if (id.IsNullOrWhiteSpace())
                        {
                            dr["ID"] = "0";
                        }
                        else 
                        {
                            dr["ID"] = id;
                        }
                        dtBorrar.Rows.Add(dr);
                        Session["dtBorrar"] = dtBorrar;
                        dt.Rows.Remove(filaABorrar);

                        GrillaSeleccionados.DataSource = dt;
                        GrillaSeleccionados.DataBind();
                        Session["seleccionPS"] = dt;

                        UpdatePanel1.Update();
                    }
                    else 
                    {
                        string mensaje = "No se encontró el equipo a eliminar en la lista de equipos seleccionado.";
                        MostrarAlerta(mensaje, NotificationType.error);
                    }

                }
            }
            catch (Exception ex)
            {
                string mensaje = "Error al eliminar el detalle, error: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        protected void btnAgregarP_Click(object sender, EventArgs e)
        {
        }

        protected void GrillaSeleccionados_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GrillaSeleccionados.PageIndex = e.NewPageIndex;
            DataTable dt = (DataTable)Session["seleccionPS"];
            GrillaSeleccionados.DataSource = dt;
            GrillaSeleccionados.DataBind();
            UpdatePanel1.Update();
        }

        protected void GrillaProductos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GrillaProductos.PageIndex = e.NewPageIndex;
            CargarEquipos();
        }
    }
}