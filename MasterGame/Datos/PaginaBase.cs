using System;
using System.Web;
using System.Web.UI;

namespace MasterGame.Datos
{
    public class PaginaBase : Page
    {
        private const string ClaveFlash = "MG_Flash";

        protected virtual bool RequiereLogin { get { return false; } }

        protected virtual string[] RolesPermitidos { get { return null; } }

        protected virtual string PermisoRequerido { get { return null; } }

        protected virtual string[] AlgunPermiso { get { return null; } }

        protected UsuarioSesion Usuario { get { return UsuarioSesion.Actual; } }

        protected override void OnInit(EventArgs e)
        {
            if (Session["MG_Inicio"] == null) Session["MG_Inicio"] = DateTime.Now;
            ViewStateUserKey = Session.SessionID;

            var u = UsuarioSesion.Actual;
            if (u != null)
            {
                var fresco = UsuarioSesion.Cargar(u.IdUsuario);
                if (fresco == null) { UsuarioSesion.Cerrar(); u = null; }
                else { UsuarioSesion.Guardar(fresco); u = fresco; }
            }

            bool necesitaLogin = RequiereLogin || RolesPermitidos != null || PermisoRequerido != null || AlgunPermiso != null;
            if (necesitaLogin && u == null)
            {
                Response.Redirect("~/Login.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.RawUrl), true);
                return;
            }

            if (u != null)
            {
                bool rolOk = RolesPermitidos == null || Array.IndexOf(RolesPermitidos, u.Rol) >= 0;
                bool permisoOk = PermisoRequerido == null || u.Tiene(PermisoRequerido);
                if (permisoOk && AlgunPermiso != null)
                    permisoOk = Array.Exists(AlgunPermiso, p => u.Tiene(p));
                if (!rolOk || !permisoOk)
                {
                    Flash("No tienes permiso para entrar a esa pagina.", "error");
                    Response.Redirect("~/Default.aspx", true);
                    return;
                }
            }
            base.OnInit(e);
        }

        protected SiteMaster Principal { get { return Master as SiteMaster; } }

        protected void Aviso(string mensaje, string tipo = "ok")
        {
            if (Principal != null) Principal.MostrarAviso(mensaje, tipo);
        }

        protected void MostrarError(Exception ex)
        {
            Aviso(Db.MensajeError(ex), "error");
        }

        protected void Flash(string mensaje, string tipo = "ok")
        {
            Session[ClaveFlash] = tipo + "|" + mensaje;
        }

        internal static string[] LeerFlash(System.Web.SessionState.HttpSessionState s)
        {
            var v = s == null ? null : s[ClaveFlash] as string;
            if (v == null) return null;
            s.Remove(ClaveFlash);
            var i = v.IndexOf('|');
            return new[] { v.Substring(0, i), v.Substring(i + 1) };
        }

        protected int QueryInt(string nombre)
        {
            int v;
            return int.TryParse(Request.QueryString[nombre], out v) ? v : 0;
        }

        protected void RedirigirAqui()
        {
            Response.Redirect(Request.RawUrl, false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
