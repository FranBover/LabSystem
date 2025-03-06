using CapaNegocios;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static LabSystemPP3.Notificacion.Enum;

namespace LabSystemPP3.PantallaProductos
{
    public partial class RecuperarProducto : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ConfirmacionDeOpciones();
            if (!IsPostBack)
            {
                CargarProductos();
            }
        }

        protected void Grilla_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            if (e.CommandName == "Recuperar")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                Session["idProd"] = Grilla.DataKeys[index].Values["ID_PRODUCTO"].ToString();
                string mensaje = "¿Seguro que desea recuperar el producto?";
                AlertaRecuperar(mensaje, NotificationType.warning);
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
        private void AlertaRecuperar(string mensaje, NotificationType tipo)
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
                    __doPostBack('UpdatePanel2', 'Recuperar'); // Enviar al servidor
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

            if (target == "UpdatePanel2") // Asegúrate de que coincida con el UpdatePanel
            {
                if (argument == "Recuperar")
                {
                    RecuperarProductos();
                    Session["idProd"] = "0";
                }
                else { Session["idProd"] = "0"; }
            }
        }


        private void CargarProductos()
        {

            try
            {
                Grilla.DataSourceID = null;
                Grilla.DataSource = SqlProductos;
                Grilla.DataBind();
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al cargar los productos: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }

        private void BuscarProducto()
        {

            if (RbBuscDesc.Checked)
            {
                try
                {
                    SqlBuscarproductoNom.SelectParameters["nom"].DefaultValue = txtBuscar.Text;
                    Grilla.DataSource = SqlBuscarproductoNom;
                    Grilla.DataBind();
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al buscar el producto por su nombre: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }

            if (RbBuscCod.Checked)
            {
                try
                {
                    SqlBuscarproductoCod.SelectParameters["cod"].DefaultValue = txtBuscar.Text;
                    Grilla.DataSource = SqlBuscarproductoCod;
                    Grilla.DataBind();
                }
                catch (Exception ex)
                {
                    string mensaje = "Ocurrió un error al buscar el producto por su codigo: " + ex.Message;
                    MostrarAlerta(mensaje, NotificationType.error);
                }
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtBuscar.Text.Equals(""))
            {
                CargarProductos();
            }
            else
            {
                BuscarProducto();
            }
        }


        protected void Grilla_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            Grilla.PageIndex = e.NewPageIndex;
            if (txtBuscar.Text.Equals(""))
            {
                Grilla.DataSource = SqlProductos;
                Grilla.DataBind();
            }
            else
            {
                BuscarProducto();
            }
        }

        private void RecuperarProductos()
        {
            try
            {
                SqlProductos.DeleteParameters["id"].DefaultValue = Session["idProd"].ToString();
                SqlProductos.DeleteParameters["visible"].DefaultValue = "1";
                SqlProductos.Delete();
                Grilla.DataSourceID = null;
                Grilla.DataSource = SqlProductos;
                Grilla.DataBind();
                UpdatePanel2.Update();
                MostrarAlerta("Se recupero el producto con éxito", NotificationType.success);//esto no se esta mostrando!!!!
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al recuperar el producto: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }


    }
}