using System;
using System.Web.UI.WebControls;
using MasterGame.Datos;

namespace MasterGame.Trabajador
{
    public partial class Asignaciones : PaginaBase
    {
        protected override string[] RolesPermitidos { get { return new[] { Roles.Trabajador }; } }

        protected bool VerHistorial { get { return Request.QueryString["ver"] == "historial"; } }

        protected bool EsAbierta(object estado)
        {
            var s = Convert.ToString(estado);
            return s == "Pendiente" || s == "Confirmada";
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) Cargar();
        }

        private void Cargar()
        {
            try
            {
                var k = Db.Tabla(@"SELECT
                        SUM(CASE WHEN FechaReserva = CAST(GETDATE() AS DATE) AND Estado IN ('Pendiente','Confirmada') THEN 1 ELSE 0 END) AS Hoy,
                        SUM(CASE WHEN Estado IN ('Pendiente','Confirmada') THEN 1 ELSE 0 END) AS Pendientes,
                        SUM(CASE WHEN Estado = 'Finalizada' THEN 1 ELSE 0 END) AS Finalizadas
                    FROM dbo.vw_ResumenReservas WHERE IdTrabajador = @t", Db.P("@t", Usuario.IdUsuario)).Rows[0];
                litHoy.Text = Convert.ToString(k["Hoy"] == DBNull.Value ? 0 : k["Hoy"]);
                litPendientes.Text = Convert.ToString(k["Pendientes"] == DBNull.Value ? 0 : k["Pendientes"]);
                litFinalizadas.Text = Convert.ToString(k["Finalizadas"] == DBNull.Value ? 0 : k["Finalizadas"]);

                var dt = Db.Tabla(@"SELECT IdReserva, Cliente, Telefono, FechaReserva, HoraInicio, HoraFin, Estado, Total, Saldo,
                                           Local, Modalidad, DireccionEntrega, Equipos, Observaciones
                                    FROM dbo.vw_ResumenReservas
                                    WHERE IdTrabajador = @t
                                      AND ((@hist = 0 AND Estado IN ('Pendiente','Confirmada')) OR (@hist = 1 AND Estado IN ('Finalizada','Cancelada')))
                                    ORDER BY CASE WHEN @hist = 0 THEN FechaReserva END ASC, CASE WHEN @hist = 0 THEN HoraInicio END ASC, FechaReserva DESC",
                    Db.P("@t", Usuario.IdUsuario), Db.P("@hist", VerHistorial ? 1 : 0));
                rptAsignaciones.DataSource = dt;
                rptAsignaciones.DataBind();
                phVacio.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        protected void rptAsignaciones_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Finalizar") return;
            try
            {
                Db.SpEjecutar("dbo.sp_FinalizarAsignacion",
                    Db.P("@IdReserva", Convert.ToInt32(e.CommandArgument)),
                    Db.P("@IdTrabajador", Usuario.IdUsuario));
                Aviso("Reserva #" + e.CommandArgument + " marcada como atendida.");
            }
            catch (Exception ex) { MostrarError(ex); }
            Cargar();
        }
    }
}
