using System;
using System.Web.UI.WebControls;
using MasterGame.Datos;

namespace MasterGame.Gestion
{
    public partial class Eventos : PaginaBase
    {
        protected override string PermisoRequerido { get { return Permisos.Eventos; } }

        private int EventoVisto
        {
            get { return ViewState["ev"] == null ? 0 : (int)ViewState["ev"]; }
            set { ViewState["ev"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) Cargar();
        }

        private void Cargar()
        {
            try
            {
                rptEventos.DataSource = Db.Tabla(@"SELECT IdEvento, Nombre, Tipo, Lugar, FechaEvento, HoraInicio, PrecioEntrada, Cupo, Inscritos, Activo
                                                   FROM dbo.vw_EventosResumen
                                                   ORDER BY CASE WHEN FechaEvento >= CAST(GETDATE() AS DATE) THEN 0 ELSE 1 END, FechaEvento");
                rptEventos.DataBind();
                if (EventoVisto > 0) CargarInscritos(EventoVisto);
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void CargarInscritos(int idEvento)
        {
            EventoVisto = idEvento;
            litEventoInscritos.Text = Convert.ToString(Db.Escalar("SELECT Nombre FROM dbo.Evento WHERE IdEvento = @id", Db.P("@id", idEvento)));
            var dt = Db.Tabla(@"SELECT i.IdInscripcion, u.NombreCompleto, u.Correo, u.Telefono, i.Entradas, i.Total, i.Estado, i.FechaInscripcion
                                FROM dbo.InscripcionEvento i INNER JOIN dbo.Usuario u ON u.IdUsuario = i.IdUsuario
                                WHERE i.IdEvento = @id ORDER BY i.FechaInscripcion", Db.P("@id", idEvento));
            rptInscritos.DataSource = dt;
            rptInscritos.DataBind();
            phSinInscritos.Visible = dt.Rows.Count == 0;
            phInscritos.Visible = true;
        }

        protected void rptEventos_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            try
            {
                if (e.CommandName == "Inscritos") { CargarInscritos(id); return; }
                if (e.CommandName != "Editar") return;

                var dt = Db.Tabla("SELECT * FROM dbo.Evento WHERE IdEvento = @id", Db.P("@id", id));
                if (dt.Rows.Count == 0) return;
                var r = dt.Rows[0];
                hfId.Value = id.ToString();
                txtNombre.Text = (string)r["Nombre"];
                txtDescripcion.Text = Convert.ToString(r["Descripcion"]);
                var tipo = (string)r["Tipo"];
                if (ddlTipo.Items.FindByValue(tipo) == null) ddlTipo.Items.Add(tipo);
                ddlTipo.SelectedValue = tipo;
                txtLugar.Text = (string)r["Lugar"];
                txtFecha.Text = Fmt.FechaInput(r["FechaEvento"]);
                txtHora.Text = Fmt.Hora(r["HoraInicio"]);
                txtCupo.Text = r["Cupo"].ToString();
                txtPrecio.Text = Convert.ToDecimal(r["PrecioEntrada"]).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
                chkActivo.Checked = (bool)r["Activo"];
                litTitulo.Text = "Editar evento";
                btnNuevo.Visible = true;
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        protected void rptInscritos_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Cancelar") return;
            try
            {
                Db.SpEjecutar("dbo.sp_CancelarInscripcion", Db.P("@IdInscripcion", Convert.ToInt32(e.CommandArgument)), Db.P("@IdUsuario", null));
                Aviso("Inscripcion cancelada.");
            }
            catch (Exception ex) { MostrarError(ex); }
            Cargar();
        }

        protected void btnNuevo_Click(object sender, EventArgs e) { Limpiar(); }

        private void Limpiar()
        {
            hfId.Value = "";
            txtNombre.Text = txtDescripcion.Text = txtFecha.Text = txtHora.Text = txtCupo.Text = "";
            txtLugar.Text = "Local MasterGame";
            txtPrecio.Text = "0.00";
            chkActivo.Checked = true;
            ddlTipo.SelectedIndex = 0;
            litTitulo.Text = "Nuevo evento";
            btnNuevo.Visible = false;
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;
            DateTime fecha;
            TimeSpan hora;
            int cupo, id;
            decimal precio;
            if (!Fmt.TryFecha(txtFecha.Text, out fecha)) { Aviso("La fecha no es valida.", "error"); return; }
            if (!TimeSpan.TryParse(txtHora.Text, out hora) || hora.TotalHours >= 24) { Aviso("La hora no es valida.", "error"); return; }
            if (!int.TryParse(txtCupo.Text, out cupo) || cupo < 1 || cupo > 5000) { Aviso("El cupo debe ser mayor a cero.", "error"); return; }
            if (!Fmt.TryDecimal(txtPrecio.Text, out precio) || precio < 0) { Aviso("El precio no es valido.", "error"); return; }
            bool editando = int.TryParse(hfId.Value, out id) && id > 0;
            if (!editando && fecha < DateTime.Today) { Aviso("La fecha del evento no puede ser pasada.", "error"); return; }

            try
            {
                var lugar = string.IsNullOrWhiteSpace(txtLugar.Text) ? "Local MasterGame" : txtLugar.Text.Trim();
                var desc = string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text.Trim();
                if (editando)
                {
                    var inscritos = Convert.ToInt32(Db.Escalar("SELECT ISNULL(SUM(Entradas),0) FROM dbo.InscripcionEvento WHERE IdEvento = @id AND Estado = 'Confirmada'", Db.P("@id", id)));
                    if (cupo < inscritos) { Aviso("El cupo no puede ser menor a las " + inscritos + " entradas ya separadas.", "error"); return; }
                    Db.Ejecutar(@"UPDATE dbo.Evento SET Nombre = @n, Descripcion = @d, Tipo = @t, FechaEvento = @f, HoraInicio = @h,
                                      Lugar = @l, Cupo = @c, PrecioEntrada = @p, Activo = @a WHERE IdEvento = @id",
                        Db.P("@n", txtNombre.Text.Trim()), Db.P("@d", desc), Db.P("@t", ddlTipo.SelectedValue), Db.P("@f", fecha),
                        Db.P("@h", hora), Db.P("@l", lugar), Db.P("@c", cupo), Db.P("@p", Math.Round(precio, 2)),
                        Db.P("@a", chkActivo.Checked), Db.P("@id", id));
                    Aviso("Evento actualizado.");
                }
                else
                {
                    Db.Ejecutar(@"INSERT INTO dbo.Evento (Nombre, Descripcion, Tipo, FechaEvento, HoraInicio, Lugar, Cupo, PrecioEntrada, Activo)
                                  VALUES (@n, @d, @t, @f, @h, @l, @c, @p, @a)",
                        Db.P("@n", txtNombre.Text.Trim()), Db.P("@d", desc), Db.P("@t", ddlTipo.SelectedValue), Db.P("@f", fecha),
                        Db.P("@h", hora), Db.P("@l", lugar), Db.P("@c", cupo), Db.P("@p", Math.Round(precio, 2)), Db.P("@a", chkActivo.Checked));
                    Aviso("Evento creado.");
                }
                Limpiar();
                Cargar();
            }
            catch (Exception ex) { MostrarError(ex); }
        }
    }
}
