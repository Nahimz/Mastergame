using System;
using System.Data;
using System.Web.UI.WebControls;
using MasterGame.Datos;

namespace MasterGame.Cliente
{
    public partial class MisReservas : PaginaBase
    {
        protected override string[] RolesPermitidos { get { return new[] { Roles.Cliente }; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) Cargar(QueryInt("pagar"));
        }

        protected bool EsAbierta(object estado)
        {
            var s = Convert.ToString(estado);
            return s == "Pendiente" || s == "Confirmada";
        }

        private void Cargar(int seleccionar)
        {
            try
            {
                var dt = Db.Tabla(@"SELECT IdReserva, FechaReserva, HoraInicio, HoraFin, Estado, Total, Pagado, Saldo,
                                           Local, Modalidad, DireccionEntrega, Equipos
                                    FROM dbo.vw_ResumenReservas WHERE IdUsuario = @u
                                    ORDER BY CASE WHEN Estado IN ('Pendiente','Confirmada') THEN 0 ELSE 1 END, FechaReserva DESC, IdReserva DESC",
                    Db.P("@u", Usuario.IdUsuario));
                rptReservas.DataSource = dt;
                rptReservas.DataBind();
                phVacio.Visible = dt.Rows.Count == 0;

                ddlReservaPago.Items.Clear();
                foreach (DataRow r in dt.Rows)
                {
                    if (Convert.ToDecimal(r["Saldo"]) > 0 && EsAbierta(r["Estado"]))
                        ddlReservaPago.Items.Add(new ListItem("#" + r["IdReserva"] + " - " + Fmt.Fecha(r["FechaReserva"]), r["IdReserva"].ToString()));
                }
                var hay = ddlReservaPago.Items.Count > 0;
                phPagoForm.Visible = hay;
                phSinSaldo.Visible = !hay;
                if (hay)
                {
                    var item = ddlReservaPago.Items.FindByValue(seleccionar.ToString());
                    if (item != null) ddlReservaPago.SelectedValue = item.Value;
                    MostrarSaldo();
                }
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void MostrarSaldo()
        {
            int id;
            if (!int.TryParse(ddlReservaPago.SelectedValue, out id)) return;
            var saldo = Db.Escalar("SELECT Total - dbo.fn_TotalPagado(IdReserva) FROM dbo.Reserva WHERE IdReserva = @id AND IdUsuario = @u",
                Db.P("@id", id), Db.P("@u", Usuario.IdUsuario));
            var s = saldo == null ? 0m : Convert.ToDecimal(saldo);
            litSaldo.Text = Server.HtmlEncode(Fmt.Soles(s));
            txtMonto.Text = s.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
        }

        protected void ddlReservaPago_SelectedIndexChanged(object sender, EventArgs e)
        {
            try { MostrarSaldo(); } catch (Exception ex) { MostrarError(ex); }
        }

        protected void rptReservas_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "Pagar") { Cargar(id); return; }
            if (e.CommandName == "Cancelar")
            {
                try
                {
                    Db.SpEjecutar("dbo.sp_CancelarReserva", Db.P("@IdReserva", id), Db.P("@IdUsuario", Usuario.IdUsuario));
                    Aviso("La reserva #" + id + " fue cancelada.");
                }
                catch (Exception ex) { MostrarError(ex); }
                Cargar(0);
            }
        }

        protected void btnPagar_Click(object sender, EventArgs e)
        {
            int id;
            decimal monto;
            if (!int.TryParse(ddlReservaPago.SelectedValue, out id)) return;
            if (!Fmt.TryDecimal(txtMonto.Text, out monto) || monto <= 0) { Aviso("Ingresa un monto valido.", "error"); return; }

            try
            {
                Db.Sp("dbo.sp_RegistrarPago",
                    Db.P("@IdReserva", id),
                    Db.P("@Monto", Math.Round(monto, 2)),
                    Db.P("@MetodoPago", ddlMetodo.SelectedValue),
                    Db.P("@IdUsuario", Usuario.IdUsuario));
                Aviso("Pago de " + Fmt.Soles(monto) + " registrado en la reserva #" + id + ".");
            }
            catch (Exception ex) { MostrarError(ex); }
            Cargar(id);
        }
    }
}
