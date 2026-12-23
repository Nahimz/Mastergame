using System;
using System.Data;
using System.Text;
using MasterGame.Datos;

namespace MasterGame.Gestion
{
    public partial class Panel : PaginaBase
    {
        protected override string[] RolesPermitidos { get { return new[] { Roles.Administrador, Roles.Trabajador }; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            var u = Usuario;
            litNombre.Text = u.NombreCompleto.Split(' ')[0];
            litFecha.Text = Fmt.FechaLarga(DateTime.Today);

            bool verReservas = u.Tiene(Permisos.Reservas) || u.Tiene(Permisos.Pagos) || u.Tiene(Permisos.Boletas);
            lnkReservas.Visible = lnkTodas.Visible = verReservas;
            lnkEquipos.Visible = u.Tiene(Permisos.Equipos);
            lnkEventos.Visible = u.Tiene(Permisos.Eventos);
            lnkReportes.Visible = u.Tiene(Permisos.Reportes);
            lnkUsuarios.Visible = u.EsAdmin;
            lnkAsignaciones.Visible = u.EsTrabajador;

            try
            {
                var k = Db.Tabla(@"SELECT
                        (SELECT COUNT(*) FROM dbo.vw_ResumenReservas WHERE FechaReserva = CAST(GETDATE() AS DATE) AND Estado IN ('Pendiente','Confirmada')) AS Hoy,
                        (SELECT COUNT(*) FROM dbo.vw_ResumenReservas WHERE Estado = 'Pendiente') AS Pendientes,
                        (SELECT COUNT(*) FROM dbo.Reserva r INNER JOIN dbo.EstadoReserva er ON er.IdEstadoReserva = r.IdEstadoReserva
                            WHERE r.IdTrabajador IS NULL AND er.Nombre IN ('Pendiente','Confirmada')) AS SinAsignar,
                        (SELECT ISNULL(SUM(Monto), 0) FROM dbo.Pago WHERE YEAR(FechaPago) = YEAR(GETDATE()) AND MONTH(FechaPago) = MONTH(GETDATE())) AS CobradoMes").Rows[0];
                litHoy.Text = k["Hoy"].ToString();
                litPendientes.Text = k["Pendientes"].ToString();
                litSinAsignar.Text = k["SinAsignar"].ToString();
                litCobradoMes.Text = Server.HtmlEncode(Fmt.Soles(k["CobradoMes"]));

                var dt = verReservas
                    ? Db.Tabla(@"SELECT TOP 8 IdReserva, Cliente, FechaReserva, HoraInicio, HoraFin, Estado, Equipos, Trabajador
                                 FROM dbo.vw_ResumenReservas
                                 WHERE FechaReserva >= CAST(GETDATE() AS DATE) AND Estado IN ('Pendiente','Confirmada')
                                 ORDER BY FechaReserva, HoraInicio")
                    : new DataTable();
                rptProximas.DataSource = dt;
                rptProximas.DataBind();
                phSinProximas.Visible = dt.Rows.Count == 0;

                var sb = new StringBuilder();
                foreach (DataRow p in Db.Tabla("SELECT Codigo, Nombre FROM dbo.Permiso ORDER BY Nombre").Rows)
                {
                    bool tiene = u.Tiene((string)p["Codigo"]);
                    sb.Append("<span class=\"chip").Append(tiene ? " on" : "").Append("\">")
                      .Append(Server.HtmlEncode((string)p["Nombre"])).Append("</span>");
                }
                litPermisos.Text = sb.ToString();
            }
            catch (Exception ex) { MostrarError(ex); }
        }
    }
}
