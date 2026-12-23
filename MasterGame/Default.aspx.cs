using System;
using MasterGame.Datos;

namespace MasterGame
{
    public partial class _Default : PaginaBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            try
            {
                var stats = Db.Tabla(@"SELECT
                        (SELECT COUNT(*) FROM dbo.Equipo WHERE Estado = 'Disponible') AS Equipos,
                        (SELECT COUNT(*) FROM dbo.Categoria) AS Categorias,
                        (SELECT COUNT(*) FROM dbo.Evento WHERE Activo = 1 AND FechaEvento >= CAST(GETDATE() AS DATE)) AS Eventos,
                        (SELECT COUNT(*) FROM dbo.Local WHERE Activo = 1) AS Locales").Rows[0];
                litEquipos.Text = stats["Equipos"].ToString();
                litCategorias.Text = stats["Categorias"].ToString();
                litEventos.Text = stats["Eventos"].ToString();
                litLocales.Text = stats["Locales"].ToString();

                rptEquipos.DataSource = Db.Tabla(@"SELECT TOP 6 IdEquipo, Nombre, Descripcion, Categoria, Icono, PrecioHora
                        FROM dbo.vw_DisponibilidadEquipos WHERE Estado = 'Disponible' ORDER BY PrecioHora DESC, Nombre");
                rptEquipos.DataBind();

                var eventos = Db.Tabla(@"SELECT TOP 3 IdEvento, Nombre, Tipo, FechaEvento, HoraInicio, PrecioEntrada
                        FROM dbo.Evento WHERE Activo = 1 AND FechaEvento >= CAST(GETDATE() AS DATE) ORDER BY FechaEvento, HoraInicio");
                rptEventos.DataSource = eventos;
                rptEventos.DataBind();
                phSinEventos.Visible = eventos.Rows.Count == 0;
            }
            catch (Exception ex) { MostrarError(ex); }

            litDelivery.Text = Server.HtmlEncode(Fmt.Soles(Fmt.CostoDelivery));

            var u = Usuario;
            if (u != null)
            {
                if (u.EsCliente) { lnkAccion.NavigateUrl = "~/Cliente/Reservar.aspx"; lnkAccion.Text = "<i class=\"bi bi-calendar-plus\"></i> Reservar ahora"; }
                else { lnkAccion.NavigateUrl = u.EsTrabajador ? "~/Trabajador/Asignaciones.aspx" : "~/Gestion/Panel.aspx"; lnkAccion.Text = "<i class=\"bi bi-speedometer2\"></i> Ir a mi panel"; }
            }
        }
    }
}
