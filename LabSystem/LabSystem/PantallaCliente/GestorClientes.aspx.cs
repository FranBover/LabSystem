using CapaEntidades;
using CapaNegocios;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static LabSystemPP3.Notificacion.Enum;

namespace LabSystemPP3.PantallaCliente
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ConfirmacionDeOpciones();
            LblResOpe("");
            ModalLblResOpe("");
            if (!IsPostBack)
            {
                VerBotonRecupClientes();
                CargarClientes();
                CargarDatos();
            }
        }

        private void VerBotonRecupClientes() 
        {
            if (Session["NombreUsuario"] != null)
            {
                int idTipo = int.Parse(Session["IdTipoUsuario"].ToString());
                if (idTipo == 1)
                {
                    btnRecupClientes.Enabled = true;
                    btnRecupClientes.Visible = true;
                }
            }
            else { Response.Redirect("~/Login/Login.aspx"); }
        }

        private void CargarClientes()
        {
            try
            {
                Grilla.DataSource = SqlDataSource1;
                Grilla.DataBind();
            }
            catch (Exception ex)
            {
                string msg = "Ocurrió un error al cargar los clientes: " + ex.Message;
                MostrarAlerta(msg,NotificationType.error);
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

        private void ModalLblResOpe(string mensaje)
        {
            ModallblResultadoOperacion.Text = mensaje;
            ModalupdpLblResOpe.Update();
        }

        protected void Grilla_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Modificar")
            {
                try
                {
                    lblTituloModal.Text = "Modificar Cliente";
                    udpTituloModal.Update();
                    lblCrear.Text = "";
                    limpiarCampos();
                    BtnAgregar.Visible = false;
                    BtnAgregar.Enabled = false;
                    BtnModificar.Visible = true;
                    BtnModificar.Enabled = true;

                    int index = Convert.ToInt32(e.CommandArgument);

                    string idCliente = Grilla.DataKeys[index].Values["ID_CLIENTE"].ToString();
                    lblIdCli.Text = idCliente;
                    int ambito = 0;
                    if (Grilla.DataKeys[index].Values["priv_pub"].ToString().ToLower().Trim().Equals("publico")) { ambito = 1; }
                    listaAmbito.SelectedIndex = ambito;

                    int iva = 0;
                    if (Grilla.DataKeys[index].Values["DESC_COND_IVA"].ToString().ToLower().Trim().Equals("monotributista")) { iva = 1; }
                    else if (Grilla.DataKeys[index].Values["DESC_COND_IVA"].ToString().ToLower().Trim().Equals("exento")) { iva = 2; }
                    listaIva.SelectedIndex = iva;


                    txtCuit.Text = Grilla.DataKeys[index].Values["CUIT_CLIENTE"].ToString();
                    txtNombre.Text = Grilla.DataKeys[index].Values["NOM_CLIENTE"].ToString();
                    txtRazonSocial.Text = Grilla.DataKeys[index].Values["RAZON_SOCIAL"].ToString();
                    TxtTelefono.Text = Grilla.DataKeys[index].Values["Telefono"].ToString();
                    string email = Grilla.DataKeys[index].Values["Email"].ToString();
                    TxtEmail.Text = string.IsNullOrEmpty(email) || email == "&nbsp;" ? string.Empty : email;
                    RequiredFieldValidator1.IsValid = true;
                    RequiredFieldValidator2.IsValid = true;
                    UpdatePanel2.Update();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "mostrarModal", "mostrarModal();", true);
                }
                catch (Exception ex)
                {
                    string msg = "Ocurrió un error al abrir la ventana modificar cliente: " + ex.Message;
                    MostrarAlerta(msg, NotificationType.error);
                }

            }
        }

        //metodo para manejar la alerta de borrado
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
                    BorrarCliente();
                    Session["IdCliente"] = "0";
                }
                else { Session["IdCliente"] = "0"; }
                Response.Redirect("~/PantallaCliente/GestorClientes.aspx");
            }
        }

        private void BorrarCliente()
        {
            try
            {
                SqlDataSource1.DeleteParameters["id"].DefaultValue = Session["IdCliente"].ToString();
                SqlDataSource1.DeleteParameters["visible"].DefaultValue = "0";
                SqlDataSource1.Delete();
                Grilla.DataSourceID = null;
                Grilla.DataSource = SqlDataSource1;
                Grilla.DataBind();
                UpdatePanel1.Update();
                string mensaje = "Se elimino al cliente con éxito";
                MostrarAlerta(mensaje, NotificationType.success);
            }
            catch (Exception ex)
            {
                string msg = "Ocurrió un error al borrar el cliente: " + ex.Message;
                MostrarAlerta(msg, NotificationType.error);
            }
        }


        public void CargarDatos()
        {
            try
            {
                listaAmbito.Items.Add(new ListItem("publico", 1.ToString()));
                listaAmbito.Items.Add(new ListItem("privado", 0.ToString()));

                CondicionIvaNegocio ivaNegocio = new CondicionIvaNegocio();
                List<CondicionIva> lista = ivaNegocio.listarIva();
                foreach (CondicionIva iva in lista)
                {
                    string idVa = iva.getIdIva().ToString();
                    listaIva.Items.Add(new ListItem(iva.getDescIva(), idVa));
                }
            }
            catch (Exception ex)
            {
                string sanitizedMessage = System.Web.HttpUtility.JavaScriptStringEncode(ex.Message);
                string msg = "Ocurrió un error al cargar el ámbito del cliente o su relación frente al IVA: " + sanitizedMessage;
                MostrarAlerta(msg, NotificationType.error);
            }
        }

        private void crearCliente()
        {
            if (!String.IsNullOrEmpty(txtCuit.Text) && !String.IsNullOrEmpty(txtNombre.Text))
            {
                try
                {
                    lblCrear.Text = "";
                    Cliente cliente = new Cliente();
                    cliente.setnombre(txtNombre.Text);
                    cliente.setrazonSocial(txtRazonSocial.Text);
                    cliente.setcuit(long.Parse(txtCuit.Text));
                    cliente.setidIva(int.Parse(listaIva.SelectedValue));
                    cliente.setprivPubid(int.Parse(listaAmbito.SelectedValue));
                    clienteNegocio clienteNegocio = new clienteNegocio();
                    int idCliente = clienteNegocio.insertar(cliente);

                    SqlDataSourceContacto.InsertParameters["idCli"].DefaultValue = idCliente.ToString();
                    SqlDataSourceContacto.InsertParameters["Tel"].DefaultValue = TxtTelefono.Text;
                    SqlDataSourceContacto.InsertParameters["Email"].DefaultValue = TxtEmail.Text;
                    SqlDataSourceContacto.Insert();
                    Grilla.DataSourceID = null;
                    Grilla.DataSource = SqlDataSource1;
                    Grilla.DataBind();
                    UpdatePanel1.Update();

                    MostrarAlerta("Se registro el cliente con éxito", NotificationType.success);

                }
                catch (Exception ex)
                {
                    string sanitizedMessage = System.Web.HttpUtility.JavaScriptStringEncode(ex.Message);
                    MostrarAlerta("Ocurrió un error al registrar al cliente: " + sanitizedMessage, NotificationType.error);
                }

            }
            else
            {
                string msg = "Complete todos los campos";
                MostrarAlerta(msg, NotificationType.warning);
            }
        }

        protected void BtnAgregar_Click(object sender, EventArgs e)
        {
            crearCliente();
            //CargarClientes();
        }


        private void BuscarClienteNombre()
        {
            try
            {
                // Cambiar el parámetro de búsqueda antes de enlazar la nueva fuente de datos
                SqlDataSource2.SelectParameters["Nombre"].DefaultValue = txtBuscar.Text;

                // Desvincular cualquier DataSource previamente asignado
                Grilla.DataSourceID = null;
                Grilla.DataSource = SqlDataSource2;  // Asignar directamente el SqlDataSource
                Grilla.DataBind();  // Enlazar los datos
                UpdatePanel1.Update();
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
                Grilla.DataSourceID = null;
                Grilla.DataSource = SqlBuscarCliRazonSocial;  // Asignar directamente el SqlDataSource
                Grilla.DataBind();  // Enlazar los datos
                UpdatePanel1.Update();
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
            else { 
                CargarClientes();
                UpdatePanel1.Update();
            }
        }
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            BuscarCliente();
        }

        protected void Grilla_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            Grilla.PageIndex = e.NewPageIndex;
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

        protected void Button3_Click(object sender, EventArgs e)
        {
            Response.Redirect("AltaCliente.aspx");
        }

        protected void Grilla_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Session["IdCliente"] = Grilla.DataKeys[e.RowIndex].Values["ID_CLIENTE"].ToString();
            AlertaBorrar("¿Seguro que quiere borrar al cliente?", NotificationType.warning);
        }

        protected void imgUpdate_Click(object sender, ImageClickEventArgs e)
        {

        }

        private void limpiarCampos()
        {
            try
            {
                txtCuit.Text = "";
                txtNombre.Text = "";
                txtRazonSocial.Text = "";
                TxtEmail.Text = "";
                TxtTelefono.Text = "";
                listaAmbito.SelectedIndex = 0;
                listaIva.SelectedIndex = 0;
                lblIdCli.Text = "";
            }
            catch (Exception ex)
            {
                string msg = "Ocurrió un error al limpiar los campos: " + ex.Message;
                MostrarAlerta(msg, NotificationType.error);
            }
        }

        private void modificarCliente()
        {
            if (!String.IsNullOrEmpty(lblIdCli.Text))
            {

                try
                {
                    Cliente cliente = new Cliente();
                    cliente.setId(int.Parse(lblIdCli.Text));
                    cliente.setnombre(txtNombre.Text);
                    cliente.setrazonSocial(txtRazonSocial.Text);
                    cliente.setcuit(long.Parse(txtCuit.Text));
                    cliente.setidIva(int.Parse(listaIva.SelectedValue));
                    cliente.setprivPubid(int.Parse(listaAmbito.SelectedValue));
                    clienteNegocio clienteNegocio = new clienteNegocio();
                    clienteNegocio.ClienteUpdate(cliente);

                    SqlDataSourceContacto.UpdateParameters["idCli"].DefaultValue = lblIdCli.Text;
                    SqlDataSourceContacto.UpdateParameters["Tel"].DefaultValue = TxtTelefono.Text;
                    SqlDataSourceContacto.UpdateParameters["Email"].DefaultValue = TxtEmail.Text;
                    SqlDataSourceContacto.Update();
                    Grilla.DataSourceID = null;
                    Grilla.DataSource = SqlDataSource1;
                    Grilla.DataBind();
                    UpdatePanel1.Update();

                    MostrarAlerta("Se modifico el cliente con éxito", NotificationType.success);
                }
                catch (Exception ex)
                {
                    string sanitizedMessage = System.Web.HttpUtility.JavaScriptStringEncode(ex.Message);
                    MostrarAlerta("Ocurrió un error al actualizar los datos del cliente: " + sanitizedMessage, NotificationType.error);
                }
            }
            else
            {
                string msg = "Seleccione un nuevo cliente para modificar";
                ModalLblResOpe(msg);
            }
        }

        protected void BtnModificar_Click(object sender, EventArgs e)
        {

            modificarCliente();
        }

        protected void BtnModal_Click(object sender, EventArgs e)
        {
            try
            {
                lblTituloModal.Text = "Agregar Cliente";
                limpiarCampos();
                RequiredFieldValidator1.IsValid = true;
                RequiredFieldValidator2.IsValid = true;
                lblCrear.Text = "";
                BtnAgregar.Visible = true;
                BtnAgregar.Enabled = true;
                BtnModificar.Visible = false;
                BtnModificar.Enabled = false;
                udpTituloModal.Update();
                UpdatePanel2.Update();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "mostrarModal", "mostrarModal();", true);
            }
            catch (Exception ex)
            {
                string msg = "Ocurrió un error al abrir la ventana Agregar cliente";
                MostrarAlerta(msg, NotificationType.error);
            }
        }

        protected void BtnCerrarModal_Click(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "cerrarModal", "cerar();", true);
                Response.Redirect("~/PantallaCliente/GestorClientes.aspx");
            }
            catch (Exception ex)
            {
                string msg = "Ocurrió un error al cerrar la ventana: "+ex.Message;
                MostrarAlerta(msg, NotificationType.error);
            }
        }

        protected void btnRecupClientes_Click(object sender, EventArgs e)
        {
            try { 
            Response.Redirect($"~/PantallaCliente/RecuperarClientes.aspx");
            }
            catch (Exception ex)
            {
                string mensaje = "Ocurrió un error al ir a la ventana recuperar cliente: " + ex.Message;
                MostrarAlerta(mensaje, NotificationType.error);
            }
        }
    }
}