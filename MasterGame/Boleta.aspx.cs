using System;
using System.Configuration;
using MasterGame.Datos;

namespace MasterGame
{
    public partial class Boleta : PaginaBase
    {
        protected override bool RequiereLogin { get { return true; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            int id = QueryInt("id");
            try
            {
                var dt = Db.Tabla("SELECT * FROM dbo.vw_ResumenReservas WHERE IdReserva = @id", Db.P("@id", id));
                var u = Usuario;
                bool permitido = dt.Rows.Count == 1 && (
                    (int)dt.Rows[0]["IdUsuario"] == u.IdUsuario ||
                    u.Tiene(Permisos.Boletas) ||
                    (u.EsTrabajador && dt.Rows[0]["IdTrabajador"] != DBNull.Value && (int)dt.Rows[0]["IdTrabajador"] == u.IdUsuario));

                if (!permitido)
                {
                    phBoleta.Visible = false;
                    Aviso("La boleta no existe o no tienes acceso a ella.", "error");
                    return;
                }

                var r = dt.Rows[0];
                litLocal.Text = Convert.ToString(r["Local"]);
                litLocalDir.Text = Convert.ToString(r["LocalDireccion"]);
                litLocalTel.Text = r["LocalTelefono"] == DBNull.Value ? "" : "Tel. " + r["LocalTelefono"];
                var ruc = ConfigurationManager.AppSettings["RUC"];
                phRuc.Visible = !string.IsNullOrWhiteSpace(ruc);
                litRuc.Text = ruc;
                litNumero.Text = Fmt.NumeroBoleta(r["IdReserva"]);
                litCliente.Text = Convert.ToString(r["Cliente"]);
                litDni.Text = r["Dni"] == DBNull.Value ? "-" : Convert.ToString(r["Dni"]);
                litEmision.Text = Fmt.FechaHora(r["FechaCreacion"]);
                litEstado.Text = Convert.ToString(r["Estado"]);
                litUso.Text = Fmt.Fecha(r["FechaReserva"]) + "  " + Fmt.Hora(r["HoraInicio"]) + " - " + Fmt.Hora(r["HoraFin"]);
                litEntrega.Text = (string)r["Modalidad"] == "Domicilio"
                    ? "Delivery: " + r["DireccionEntrega"]
                    : "En local";

                rptDetalle.DataSource = Db.Tabla("SELECT Equipo, Cantidad, Horas, PrecioHora, Subtotal FROM dbo.vw_DetalleReservas WHERE IdReserva = @id ORDER BY Equipo", Db.P("@id", id));
                rptDetalle.DataBind();

                var delivery = Convert.ToDecimal(r["CostoDelivery"]);
                phDelivery.Visible = delivery > 0;
                litDelivery.Text = Fmt.Soles(delivery);

                var total = Convert.ToDecimal(r["Total"]);
                var tasa = Fmt.TasaIgv;
                var baseImponible = Math.Round(total / (1 + tasa), 2);
                litBase.Text = Fmt.Soles(baseImponible);
                litIgvTexto.Text = "IGV (" + (tasa * 100).ToString("0.##") + "%)";
                litIgv.Text = Fmt.Soles(total - baseImponible);
                litTotal.Text = Fmt.Soles(total);
                litPagado.Text = Fmt.Soles(r["Pagado"]);
                litSaldo.Text = Fmt.Soles(r["Saldo"]);

                var pagos = Db.Tabla("SELECT FechaPago, TipoPago, MetodoPago, Monto FROM dbo.Pago WHERE IdReserva = @id ORDER BY FechaPago", Db.P("@id", id));
                rptPagos.DataSource = pagos;
                rptPagos.DataBind();
                phSinPagos.Visible = pagos.Rows.Count == 0;

                Title = "Boleta " + Fmt.NumeroBoleta(id);
            }
            catch (Exception ex) { phBoleta.Visible = false; MostrarError(ex); }
        }
    }
}
