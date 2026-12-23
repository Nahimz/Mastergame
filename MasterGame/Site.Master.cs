using System;
using System.Web.UI;
using MasterGame.Datos;

namespace MasterGame
{
    public partial class SiteMaster : MasterPage
    {
        protected string ClaseAviso = "ok";
        protected string IconoAviso = "bi-check-circle";

        public void MostrarAviso(string mensaje, string tipo)
        {
            ClaseAviso = tipo == "error" ? "error" : (tipo == "info" ? "info" : "ok");
            IconoAviso = tipo == "error" ? "bi-exclamation-octagon" : (tipo == "info" ? "bi-info-circle" : "bi-check-circle");
            litAviso.Text = mensaje;
            phAviso.Visible = true;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            var flash = PaginaBase.LeerFlash(Session);
            if (flash != null) MostrarAviso(flash[1], flash[0]);
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            var u = UsuarioSesion.Actual;
            phInvitado.Visible = u == null;
            phCuenta.Visible = u != null;
            if (u == null) return;

            litIniciales.Text = Server.HtmlEncode(u.Iniciales);
            litNombre.Text = Server.HtmlEncode(u.NombreCompleto);
            litRol.Text = Server.HtmlEncode(u.Rol);

            phCliente.Visible = u.EsCliente;
            phTrabajador.Visible = u.EsTrabajador;
            phGestion.Visible = u.EsPersonal;
            lnkReservas.Visible = u.Tiene(Permisos.Reservas) || u.Tiene(Permisos.Pagos) || u.Tiene(Permisos.Boletas);
            lnkEquipos.Visible = u.Tiene(Permisos.Equipos);
            lnkEventos.Visible = u.Tiene(Permisos.Eventos);
            lnkReportes.Visible = u.Tiene(Permisos.Reportes);
            lnkUsuarios.Visible = u.EsAdmin;
        }
    }
}
