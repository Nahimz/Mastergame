using System;
using MasterGame.Datos;

namespace MasterGame
{
    public partial class Login : PaginaBase
    {
        private const int MaxIntentos = 5;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Usuario != null) IrAInicio(Usuario);
            var ret = Request.QueryString["ReturnUrl"];
            if (Seguridad.EsUrlLocal(ret)) lnkRegistro.NavigateUrl = "~/Registro.aspx?ReturnUrl=" + Server.UrlEncode(ret);
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;

            var intentos = Session["MG_Intentos"] as int? ?? 0;
            var bloqueo = Session["MG_Bloqueo"] as DateTime?;
            if (bloqueo.HasValue && bloqueo.Value > DateTime.Now)
            {
                Aviso("Demasiados intentos fallidos. Espera un minuto e intentalo de nuevo.", "error");
                return;
            }

            try
            {
                var login = txtUsuario.Text.Trim();
                var dt = Db.Tabla(@"SELECT IdUsuario, Salt, PasswordHash, Activo FROM dbo.Usuario
                                    WHERE NombreUsuario = @login OR Correo = @login", Db.P("@login", login));

                bool ok = dt.Rows.Count == 1
                    && Seguridad.Verificar(txtPassword.Text, (string)dt.Rows[0]["Salt"], (string)dt.Rows[0]["PasswordHash"]);

                if (!ok)
                {
                    intentos++;
                    Session["MG_Intentos"] = intentos;
                    if (intentos >= MaxIntentos) { Session["MG_Bloqueo"] = DateTime.Now.AddMinutes(1); Session["MG_Intentos"] = 0; }
                    Aviso("Usuario o contrasena incorrectos.", "error");
                    return;
                }
                if (!(bool)dt.Rows[0]["Activo"])
                {
                    Aviso("Tu cuenta esta desactivada. Comunicate con MasterGame.", "error");
                    return;
                }

                Session.Remove("MG_Intentos");
                Session.Remove("MG_Bloqueo");
                var u = UsuarioSesion.Cargar((int)dt.Rows[0]["IdUsuario"]);
                UsuarioSesion.Guardar(u);

                var ret = Request.QueryString["ReturnUrl"];
                if (Seguridad.EsUrlLocal(ret))
                {
                    Response.Redirect(ret, false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                IrAInicio(u);
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void IrAInicio(UsuarioSesion u)
        {
            string destino = u.EsAdmin ? "~/Gestion/Panel.aspx"
                : u.EsTrabajador ? "~/Trabajador/Asignaciones.aspx"
                : "~/Cliente/MisReservas.aspx";
            Response.Redirect(destino, false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
