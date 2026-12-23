using System;
using System.Data;
using System.Web.UI.WebControls;
using MasterGame.Datos;

namespace MasterGame.Gestion
{
    public partial class Reservas : PaginaBase
    {
        protected override string[] RolesPermitidos { get { return new[] { Roles.Administrador, Roles.Trabajador }; } }
        protected override string[] AlgunPermiso { get { return new[] { Permisos.Reservas, Permisos.Pagos, Permisos.Boletas }; } }

        protected bool PuedeGestionar { get { return Usuario.Tiene(Permisos.Reservas); } }
        protected bool PuedePagos { get { return Usuario.Tiene(Permisos.Pagos); } }
        protected bool PuedeBoletas { get { return Usuario.Tiene(Permisos.Boletas); } }

        private DataTable _trabajadores;

        protected void Page_Load(object sender, EventArgs e)
        {
            pnlCobro.Visible = PuedePagos;
            if (!IsPostBack)
            {
                txtDesde.Text = Fmt.FechaInput(DateTime.Today.AddDays(-30));
                Cargar(QueryInt("cobrar"));
            }
        }

        protected void btnFiltrar_Click(object sender, EventArgs e) { Cargar(0); }

        private void Cargar(int cobrarId)
        {
            try
            {
                DateTime desde, hasta;
                object pDesde = Fmt.TryFecha(txtDesde.Text, out desde) ? (object)desde : null;
                object pHasta = Fmt.TryFecha(txtHasta.Text, out hasta) ? (object)hasta : null;
                var texto = txtTexto.Text.Trim();
                int idBuscado;
                int.TryParse(texto.TrimStart('#'), out idBuscado);

                var dt = Db.Tabla(@"
                    SELECT IdReserva, Cliente, Dni, Telefono, FechaReserva, HoraInicio, HoraFin, Estado, Total, Pagado, Saldo,
                           Local, Modalidad, DireccionEntrega, Equipos, IdTrabajador, Trabajador
                    FROM dbo.vw_ResumenReservas
                    WHERE (@estado = '*' OR (@estado = '' AND Estado IN ('Pendiente','Confirmada')) OR Estado = @estado)
                      AND (@desde IS NULL OR FechaReserva >= @desde)
                      AND (@hasta IS NULL OR FechaReserva <= @hasta)
                      AND (@texto = '' OR IdReserva = @id OR Cliente LIKE '%' + @texto + '%' OR Dni LIKE @texto + '%')
                    ORDER BY FechaReserva DESC, HoraInicio DESC",
                    Db.P("@estado", ddlFiltroEstado.SelectedValue),
                    Db.P("@desde", pDesde), Db.P("@hasta", pHasta),
                    Db.P("@texto", texto), Db.P("@id", idBuscado));

                _trabajadores = Db.Tabla("SELECT IdUsuario, NombreCompleto FROM dbo.Usuario WHERE Rol = 'Trabajador' AND Activo = 1 ORDER BY NombreCompleto");
                rptReservas.DataSource = dt;
                rptReservas.DataBind();
                phVacio.Visible = dt.Rows.Count == 0;

                if (PuedePagos) CargarCobro(cobrarId);
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void CargarCobro(int seleccionar)
        {
            var dt = Db.Tabla(@"SELECT IdReserva, Cliente, Saldo FROM dbo.vw_ResumenReservas
                                WHERE Estado IN ('Pendiente','Confirmada') AND Saldo > 0 ORDER BY IdReserva DESC");
            ddlCobroReserva.Items.Clear();
            foreach (DataRow r in dt.Rows)
                ddlCobroReserva.Items.Add(new ListItem("#" + r["IdReserva"] + " - " + r["Cliente"] + " (" + Fmt.Soles(r["Saldo"]) + ")", r["IdReserva"].ToString()));
            btnRegistrarPago.Enabled = dt.Rows.Count > 0;
            if (dt.Rows.Count == 0) { litCobroSaldo.Text = "Sin saldos pendientes"; txtCobroMonto.Text = ""; return; }
            var item = ddlCobroReserva.Items.FindByValue(seleccionar.ToString());
            if (item != null) ddlCobroReserva.SelectedValue = item.Value;
            MostrarSaldo();
        }

        private void MostrarSaldo()
        {
            int id;
            if (!int.TryParse(ddlCobroReserva.SelectedValue, out id)) return;
            var s = Convert.ToDecimal(Db.Escalar("SELECT Total - dbo.fn_TotalPagado(IdReserva) FROM dbo.Reserva WHERE IdReserva = @id", Db.P("@id", id)) ?? 0m);
            litCobroSaldo.Text = Fmt.Soles(s);
            txtCobroMonto.Text = s.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
        }

        protected void ddlCobroReserva_SelectedIndexChanged(object sender, EventArgs e)
        {
            try { MostrarSaldo(); } catch (Exception ex) { MostrarError(ex); }
        }

        protected void rptReservas_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem) return;
            var r = (DataRowView)e.Item.DataItem;
            var estado = (string)r["Estado"];
            bool abierta = estado == "Pendiente" || estado == "Confirmada";

            var ph = (PlaceHolder)e.Item.FindControl("phEditar");
            ph.Visible = PuedeGestionar && abierta;
            if (ph.Visible)
            {
                ((DropDownList)e.Item.FindControl("ddlEstado")).SelectedValue = estado;
                var ddlT = (DropDownList)e.Item.FindControl("ddlTrabajador");
                ddlT.DataSource = _trabajadores;
                ddlT.DataBind();
                ddlT.Items.Insert(0, new ListItem("- Sin asignar -", ""));
                if (r["IdTrabajador"] != DBNull.Value && ddlT.Items.FindByValue(r["IdTrabajador"].ToString()) != null)
                    ddlT.SelectedValue = r["IdTrabajador"].ToString();
            }

            e.Item.FindControl("btnCobrar").Visible = PuedePagos && abierta && Convert.ToDecimal(r["Saldo"]) > 0;
            e.Item.FindControl("lnkBoleta").Visible = PuedeBoletas;
        }

        protected void rptReservas_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            try
            {
                switch (e.CommandName)
                {
                    case "Estado":
                        if (!PuedeGestionar) return;
                        var nuevo = ((DropDownList)e.Item.FindControl("ddlEstado")).SelectedValue;
                        Db.SpEjecutar("dbo.sp_ActualizarEstadoReserva", Db.P("@IdReserva", id), Db.P("@NuevoEstado", nuevo));
                        Aviso("Reserva #" + id + " ahora esta " + nuevo + ".");
                        break;
                    case "Asignar":
                        if (!PuedeGestionar) return;
                        var valor = ((DropDownList)e.Item.FindControl("ddlTrabajador")).SelectedValue;
                        int idT;
                        Db.SpEjecutar("dbo.sp_AsignarTrabajador", Db.P("@IdReserva", id),
                            Db.P("@IdTrabajador", int.TryParse(valor, out idT) ? (object)idT : null));
                        Aviso(idT > 0 ? "Trabajador asignado a la reserva #" + id + "." : "Se quito el trabajador de la reserva #" + id + ".");
                        break;
                    case "Cobrar":
                        Cargar(id);
                        return;
                }
            }
            catch (Exception ex) { MostrarError(ex); }
            Cargar(0);
        }

        protected void btnRegistrarPago_Click(object sender, EventArgs e)
        {
            if (!PuedePagos) return;
            int id;
            decimal monto;
            if (!int.TryParse(ddlCobroReserva.SelectedValue, out id)) return;
            if (!Fmt.TryDecimal(txtCobroMonto.Text, out monto) || monto <= 0) { Aviso("Ingresa un monto valido.", "error"); return; }
            try
            {
                Db.Sp("dbo.sp_RegistrarPago",
                    Db.P("@IdReserva", id),
                    Db.P("@Monto", Math.Round(monto, 2)),
                    Db.P("@MetodoPago", ddlCobroMetodo.SelectedValue),
                    Db.P("@IdUsuario", null));
                Aviso("Cobro de " + Fmt.Soles(monto) + " registrado en la reserva #" + id + ".");
            }
            catch (Exception ex) { MostrarError(ex); }
            Cargar(0);
        }
    }
}
