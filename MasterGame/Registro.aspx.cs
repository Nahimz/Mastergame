using System;
using MasterGame.Datos;

namespace MasterGame
{
    public partial class Registro : PaginaBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Usuario != null)
            {
                Response.Redirect("~/Default.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;
            var errorPass = Seguridad.ValidarPassword(txtPassword.Text);
            if (errorPass != null) { Aviso(errorPass, "error"); return; }

            try
            {
                var sal = Seguridad.GenerarSal();
                var id = Convert.ToInt32(Db.SpEscalar("dbo.sp_RegistrarUsuario",
                    Db.P("@NombreUsuario", txtUsuario.Text.Trim()),
                    Db.P("@NombreCompleto", txtNombre.Text.Trim()),
                    Db.P("@Dni", txtDni.Text.Trim()),
                    Db.P("@Correo", txtCorreo.Text.Trim().ToLowerInvariant()),
                    Db.P("@Telefono", txtTelefono.Text.Trim()),
                    Db.P("@Salt", sal),
                    Db.P("@PasswordHash", Seguridad.Hash(sal, txtPassword.Text)),
                    Db.P("@Rol", Roles.Cliente)));

                UsuarioSesion.Guardar(UsuarioSesion.Cargar(id));
                Flash("Tu cuenta fue creada. Ya puedes hacer tu primera reserva.");

                var ret = Request.QueryString["ReturnUrl"];
                Response.Redirect(Seguridad.EsUrlLocal(ret) ? ret : "~/Cliente/Reservar.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex) { MostrarError(ex); }
        }
    }
}
