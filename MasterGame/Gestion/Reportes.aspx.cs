using System;
using System.Data;
using System.Globalization;
using MasterGame.Datos;

namespace MasterGame.Gestion
{
    public partial class Reportes : PaginaBase
    {
        protected override string PermisoRequerido { get { return Permisos.Reportes; } }

        protected decimal MaxFecha = 1, MaxTop = 1;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            var hoy = DateTime.Today;
            txtDesde.Text = Fmt.FechaInput(new DateTime(hoy.Year, hoy.Month, 1).AddMonths(-1));
            txtHasta.Text = Fmt.FechaInput(hoy.AddDays(30));
            Cargar();
        }

        protected void btnVer_Click(object sender, EventArgs e) { Cargar(); }

        protected string Ancho(object valor, decimal max)
        {
            var v = valor == DBNull.Value ? 0 : Convert.ToDecimal(valor);
            return Math.Max(2, Math.Round(v * 100 / (max <= 0 ? 1 : max))).ToString(CultureInfo.InvariantCulture);
        }

        private void Cargar()
        {
            DateTime desde, hasta;
            if (!Fmt.TryFecha(txtDesde.Text, out desde) || !Fmt.TryFecha(txtHasta.Text, out hasta) || hasta < desde)
            {
                Aviso("Revisa el rango de fechas.", "error");
                return;
            }
            try
            {
                var fechas = Db.Sp("dbo.sp_ReporteIngresosPorFecha", Db.P("@FechaInicio", desde), Db.P("@FechaFin", hasta));
                decimal reservado = 0, cobrado = 0; int n = 0;
                foreach (DataRow r in fechas.Rows)
                {
                    var t = Convert.ToDecimal(r["TotalReservado"]);
                    reservado += t; cobrado += Convert.ToDecimal(r["TotalCobrado"]); n += Convert.ToInt32(r["CantidadReservas"]);
                    if (t > MaxFecha) MaxFecha = t;
                }
                litReservas.Text = n.ToString();
                litReservado.Text = Server.HtmlEncode(Fmt.Soles(reservado));
                litCobrado.Text = Server.HtmlEncode(Fmt.Soles(cobrado));
                litPorCobrar.Text = Server.HtmlEncode(Fmt.Soles(reservado - cobrado));
                rptFechas.DataSource = fechas;
                rptFechas.DataBind();
                phSinFechas.Visible = fechas.Rows.Count == 0;

                var top = Db.Sp("dbo.sp_ReporteEquiposMasReservados", Db.P("@Top", 6));
                foreach (DataRow r in top.Rows) MaxTop = Math.Max(MaxTop, Convert.ToDecimal(r["VecesReservado"]));
                rptTop.DataSource = top;
                rptTop.DataBind();

                rptIngresos.DataSource = Db.Tabla("SELECT Equipo, Categoria, TotalReservas, IngresoTotal FROM dbo.vw_IngresosPorEquipo ORDER BY IngresoTotal DESC");
                rptIngresos.DataBind();
            }
            catch (Exception ex) { MostrarError(ex); }
        }
    }
}
