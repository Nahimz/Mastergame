using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.UI.WebControls;
using MasterGame.Datos;

namespace MasterGame.Cliente
{
    public partial class Reservar : PaginaBase
    {
        protected override string[] RolesPermitidos { get { return new[] { Roles.Cliente }; } }

        private Dictionary<int, int> _cantidades = new Dictionary<int, int>();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            for (int h = 10; h <= 22; h++) ddlHora.Items.Add(new ListItem(h.ToString("00") + ":00", h.ToString()));
            for (int h = 1; h <= 12; h++) ddlHoras.Items.Add(new ListItem(h + (h == 1 ? " hora" : " horas"), h.ToString()));

            var ahora = DateTime.Now;
            var fecha = ahora.Hour >= 21 ? ahora.Date.AddDays(1) : ahora.Date;
            var hora = fecha == ahora.Date ? Math.Max(10, ahora.Hour + 1) : 16;
            txtFecha.Text = Fmt.FechaInput(fecha);
            txtFecha.Attributes["min"] = Fmt.FechaInput(ahora.Date);
            ddlHora.SelectedValue = Math.Min(22, hora).ToString();
            ddlHoras.SelectedValue = "2";

            try
            {
                ddlLocal.DataSource = Db.Tabla("SELECT IdLocal, Nombre + ' - ' + Direccion AS Texto FROM dbo.Local WHERE Activo = 1 ORDER BY IdLocal");
                ddlLocal.DataBind();
            }
            catch (Exception ex) { MostrarError(ex); }

            int preseleccion = QueryInt("equipo");
            if (preseleccion > 0) _cantidades[preseleccion] = 1;
            CargarEquipos();
        }

        protected void Horario_Changed(object sender, EventArgs e)
        {
            LeerCantidades();
            CargarEquipos();
        }

        private bool LeerHorario(out DateTime fecha, out TimeSpan inicio, out int horas)
        {
            int h;
            inicio = TimeSpan.FromHours(int.TryParse(ddlHora.SelectedValue, out h) ? h : 10);
            if (!int.TryParse(ddlHoras.SelectedValue, out horas)) horas = 1;
            return Fmt.TryFecha(txtFecha.Text, out fecha);
        }

        private void LeerCantidades()
        {
            _cantidades.Clear();
            foreach (RepeaterItem it in rptItems.Items)
            {
                int id, c;
                var hf = (HiddenField)it.FindControl("hfId");
                var tx = (TextBox)it.FindControl("txtCant");
                if (int.TryParse(hf.Value, out id) && int.TryParse(tx.Text, out c) && c > 0) _cantidades[id] = c;
            }
        }

        private void CargarEquipos()
        {
            DateTime fecha; TimeSpan inicio; int horas;
            if (!LeerHorario(out fecha, out inicio, out horas)) fecha = DateTime.Today;

            var fin = inicio.Add(TimeSpan.FromHours(horas));
            var finConsulta = fin >= TimeSpan.FromHours(24) ? new TimeSpan(23, 59, 59) : fin;
            litHorario.Text = Fmt.Fecha(fecha) + ", " + inicio.ToString(@"hh\:mm") + " a " + (fin >= TimeSpan.FromHours(24) ? "24:00+" : fin.ToString(@"hh\:mm"));

            try
            {
                rptItems.DataSource = Db.Tabla(@"
                    SELECT e.IdEquipo, e.Nombre, c.Nombre AS Categoria, c.Icono, e.PrecioHora, e.Stock,
                           e.Stock - ISNULL((
                               SELECT SUM(dr.Cantidad)
                               FROM dbo.DetalleReserva dr
                               INNER JOIN dbo.Reserva r ON r.IdReserva = dr.IdReserva
                               INNER JOIN dbo.EstadoReserva er ON er.IdEstadoReserva = r.IdEstadoReserva
                               WHERE dr.IdEquipo = e.IdEquipo AND r.FechaReserva = @fecha
                                 AND er.Nombre IN ('Pendiente', 'Confirmada')
                                 AND @ini < r.HoraFin AND @fin > r.HoraInicio), 0) AS Libres
                    FROM dbo.Equipo e
                    INNER JOIN dbo.Categoria c ON c.IdCategoria = e.IdCategoria
                    WHERE e.Estado = 'Disponible'
                    ORDER BY c.IdCategoria, e.Nombre",
                    Db.P("@fecha", fecha), Db.P("@ini", inicio), Db.P("@fin", finConsulta));
                rptItems.DataBind();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        protected void rptItems_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem) return;
            var fila = (DataRowView)e.Item.DataItem;
            var id = (int)fila["IdEquipo"];
            var libres = Math.Max(0, Convert.ToInt32(fila["Libres"]));
            var tx = (TextBox)e.Item.FindControl("txtCant");
            tx.Attributes["max"] = Math.Min(10, libres).ToString();
            int c;
            if (_cantidades.TryGetValue(id, out c)) tx.Text = Math.Min(c, Math.Max(libres, 0)).ToString();
            if (libres == 0) tx.Enabled = false;
        }

        protected void btnReservar_Click(object sender, EventArgs e)
        {
            LeerCantidades();
            if (_cantidades.Count == 0) { Aviso("Elige al menos un equipo.", "error"); CargarEquipos(); return; }

            DateTime fecha; TimeSpan inicio; int horas;
            if (!LeerHorario(out fecha, out inicio, out horas)) { Aviso("Elige una fecha valida.", "error"); CargarEquipos(); return; }

            var json = new StringBuilder("[");
            foreach (var kv in _cantidades)
            {
                if (json.Length > 1) json.Append(',');
                json.Append("{\"id\":").Append(kv.Key).Append(",\"c\":").Append(kv.Value).Append('}');
            }
            json.Append(']');

            var modalidad = rblModalidad.SelectedValue == "Domicilio" ? "Domicilio" : "Local";
            int idLocal;
            int.TryParse(ddlLocal.SelectedValue, out idLocal);

            try
            {
                var id = Convert.ToInt32(Db.SpEscalar("dbo.sp_CrearReserva",
                    Db.P("@IdUsuario", Usuario.IdUsuario),
                    Db.P("@IdLocal", idLocal),
                    Db.P("@Items", json.ToString()),
                    Db.P("@FechaReserva", fecha),
                    Db.P("@HoraInicio", inicio),
                    Db.P("@Horas", horas),
                    Db.P("@Modalidad", modalidad),
                    Db.P("@DireccionEntrega", modalidad == "Domicilio" ? txtDireccion.Text.Trim() : null),
                    Db.P("@CostoDelivery", Fmt.CostoDelivery),
                    Db.P("@Observaciones", txtObs.Text.Trim())));

                Flash("Reserva #" + id + " registrada. Paga un adelanto o el total para confirmarla.");
                Response.Redirect("~/Cliente/MisReservas.aspx?pagar=" + id, false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                MostrarError(ex);
                CargarEquipos();
            }
        }
    }
}
