using CapaEntidades;
using CapaNegocios;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static LabSystemPP3.Notificacion.Enum;

namespace LabSystemPP3.PantallaCuenta
{
    public partial class GestionarCuenta : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ConfirmacionDeOpciones();
            if (!IsPostBack)
            {
                LblUsuario.Text = Session["NombreUsuario"].ToString();
            }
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
                    __doPostBack('UpdatePanel2', 'Aceptar'); // Enviar al servidor
                }} else if (result.isDenied) {{
                }}
                }});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "cancelarAlerta", script, true);
        }

        private void ConfirmacionDeOpciones()
        {
            string target = Request.Form["__EVENTTARGET"];
            string argument = Request.Form["__EVENTARGUMENT"];

            if (target == "UpdatePanel2") // Asegúrate de que coincida con el UpdatePanel
            {
                if (argument == "Aceptar")
                {
                    Response.Redirect("~/PantallaCuenta/GestionarCuenta.aspx");
                }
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
        protected void BtnModificar_Click(object sender, EventArgs e)
        {
            UsuarioNegocio un = new UsuarioNegocio();
            try
            {
                if (CbUsu.Checked && TbNuevaCont.Text.Equals("") && TbRepetirCont.Text.Equals(""))
                {
                    Usuario usu = un.Login(LblUsuario.Text.Trim(), TbContraseña.Text.Trim());
                    if (usu.nombre != null)
                    {
                        string nombre;
                        nombre = TbUsuario.Text;
                        int idTipo = int.Parse(Session["IdTipoUsuario"].ToString());
                        int idUsuario = int.Parse(Session["IdSesionUsuario"].ToString());
                        string clave = TbContraseña.Text;
                        int resultado = un.ModificarUsu(nombre, clave, idUsuario, idTipo);

                        if (resultado > 0)
                        {
                            Session["NombreUsuario"] = TbUsuario.Text;

                            AlertaRegistrado("se modificaron datos con exito", NotificationType.success);
                        }
                        else
                        {
                            AlertaRegistrado("No se pudieron actualizar los datos", NotificationType.error);
                        }
                    }
                    else
                    {
                        AlertaRegistrado("No se encontro el usuario con dichos datos", NotificationType.error);
                    }
                }
                else
                {
                    if (TbNuevaCont.Text.Equals(TbRepetirCont.Text))
                    {

                        Usuario usu = un.Login(LblUsuario.Text.Trim(), TbContraseña.Text.Trim());
                        if (usu.nombre != null)
                        {
                            string nombre;
                            if (CbUsu.Checked)
                            { nombre = TbUsuario.Text; }
                            else { nombre = Session["NombreUsuario"].ToString(); }
                            int idTipo = int.Parse(Session["IdTipoUsuario"].ToString());
                            int idUsuario = int.Parse(Session["IdSesionUsuario"].ToString());
                            string clave = TbNuevaCont.Text;
                            int resultado = un.ModificarUsu(nombre, clave, idUsuario, idTipo);

                            if (resultado > 0)
                            {
                                if (CbUsu.Checked)
                                {
                                    Session["NombreUsuario"] = TbUsuario.Text;
                                }

                                AlertaRegistrado("se modificaron datos con exito", NotificationType.success);
                            }
                            else
                            {
                                AlertaRegistrado("No se pudieron actualizar los datos", NotificationType.error);
                            }
                        }
                        else
                        {
                            AlertaRegistrado("No se encontro el usuario con dichos datos", NotificationType.error);
                        }
                    }
                    else { MostrarAlerta("Las contraseñas no coinciden", NotificationType.warning); }
                }
            }
            catch (Exception ex)
            {
                string sanitizedMessage = System.Web.HttpUtility.JavaScriptStringEncode(ex.Message);
                AlertaRegistrado("Ocurrió un error al actualizar los datos: " + sanitizedMessage, NotificationType.error);
            }
        }

        protected void CbUsu_CheckedChanged(object sender, EventArgs e)
        {
            if (CbUsu.Checked)
            {
                TbUsuario.Enabled = true;
            }
            else { TbUsuario.Enabled = false; }
        }
    }
}