using System;
using System.Web.UI.WebControls;
using MasterGame.Datos;

namespace MasterGame.Gestion
{
    public partial class Equipos : PaginaBase
    {
        protected override string PermisoRequerido { get { return Permisos.Equipos; } }

        private static readonly string[] EstadosValidos = { "Disponible", "Mantenimiento", "Baja" };

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) Cargar();
        }

        private void Cargar()
        {
            try
            {
                var cats = Db.Tabla(@"SELECT c.IdCategoria, c.Nombre, c.Descripcion, c.Icono,
                                        (SELECT COUNT(*) FROM dbo.Equipo e WHERE e.IdCategoria = c.IdCategoria) AS Equipos
                                      FROM dbo.Categoria c ORDER BY c.IdCategoria");
                rptCategorias.DataSource = cats;
                rptCategorias.DataBind();

                var sel = ddlCategoria.SelectedValue;
                ddlCategoria.DataSource = cats;
                ddlCategoria.DataBind();
                if (ddlCategoria.Items.FindByValue(sel) != null) ddlCategoria.SelectedValue = sel;

                rptEquipos.DataSource = Db.Tabla(@"SELECT e.IdEquipo, e.Nombre, e.Descripcion, e.PrecioHora, e.Stock, e.Estado, c.Nombre AS Categoria, c.Icono
                                                   FROM dbo.Equipo e INNER JOIN dbo.Categoria c ON c.IdCategoria = e.IdCategoria
                                                   ORDER BY CASE e.Estado WHEN 'Disponible' THEN 0 WHEN 'Mantenimiento' THEN 1 ELSE 2 END, c.IdCategoria, e.Nombre");
                rptEquipos.DataBind();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        protected void rptEquipos_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Editar") return;
            var dt = Db.Tabla("SELECT * FROM dbo.Equipo WHERE IdEquipo = @id", Db.P("@id", Convert.ToInt32(e.CommandArgument)));
            if (dt.Rows.Count == 0) return;
            var r = dt.Rows[0];
            hfIdEquipo.Value = r["IdEquipo"].ToString();
            txtNombre.Text = (string)r["Nombre"];
            txtDescripcion.Text = Convert.ToString(r["Descripcion"]);
            txtPrecio.Text = Convert.ToDecimal(r["PrecioHora"]).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
            txtStock.Text = r["Stock"].ToString();
            ddlEstado.SelectedValue = (string)r["Estado"];
            if (ddlCategoria.Items.FindByValue(r["IdCategoria"].ToString()) != null) ddlCategoria.SelectedValue = r["IdCategoria"].ToString();
            litTituloEquipo.Text = "Editar equipo #" + r["IdEquipo"];
            btnNuevoEquipo.Visible = true;
        }

        protected void btnNuevoEquipo_Click(object sender, EventArgs e) { LimpiarEquipo(); }

        private void LimpiarEquipo()
        {
            hfIdEquipo.Value = "";
            txtNombre.Text = txtDescripcion.Text = txtPrecio.Text = txtStock.Text = "";
            ddlEstado.SelectedIndex = 0;
            litTituloEquipo.Text = "Nuevo equipo";
            btnNuevoEquipo.Visible = false;
        }

        protected void btnGuardarEquipo_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;
            decimal precio;
            int stock, idCat, id;
            if (!Fmt.TryDecimal(txtPrecio.Text, out precio) || precio <= 0 || precio > 999) { Aviso("El precio por hora debe ser mayor a 0.", "error"); return; }
            if (!int.TryParse(txtStock.Text, out stock) || stock < 0 || stock > 999) { Aviso("El stock no es valido.", "error"); return; }
            if (!int.TryParse(ddlCategoria.SelectedValue, out idCat)) { Aviso("Elige una categoria.", "error"); return; }
            var estado = ddlEstado.SelectedValue;
            if (Array.IndexOf(EstadosValidos, estado) < 0) return;

            try
            {
                var ps = new[] {
                    Db.P("@cat", idCat), Db.P("@nom", txtNombre.Text.Trim()),
                    Db.P("@des", string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text.Trim()),
                    Db.P("@pre", Math.Round(precio, 2)), Db.P("@stk", stock), Db.P("@est", estado) };

                if (int.TryParse(hfIdEquipo.Value, out id) && id > 0)
                {
                    var lista = new System.Collections.Generic.List<System.Data.SqlClient.SqlParameter>(ps) { Db.P("@id", id) };
                    Db.Ejecutar(@"UPDATE dbo.Equipo SET IdCategoria = @cat, Nombre = @nom, Descripcion = @des, PrecioHora = @pre, Stock = @stk, Estado = @est
                                  WHERE IdEquipo = @id", lista.ToArray());
                    Aviso("Equipo actualizado.");
                }
                else
                {
                    Db.Ejecutar(@"INSERT INTO dbo.Equipo (IdCategoria, Nombre, Descripcion, PrecioHora, Stock, Estado)
                                  VALUES (@cat, @nom, @des, @pre, @stk, @est)", ps);
                    Aviso("Equipo agregado al inventario.");
                }
                LimpiarEquipo();
                Cargar();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        protected void rptCategorias_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Editar") return;
            var dt = Db.Tabla("SELECT * FROM dbo.Categoria WHERE IdCategoria = @id", Db.P("@id", Convert.ToInt32(e.CommandArgument)));
            if (dt.Rows.Count == 0) return;
            var r = dt.Rows[0];
            hfIdCategoria.Value = r["IdCategoria"].ToString();
            txtCatNombre.Text = (string)r["Nombre"];
            txtCatDescripcion.Text = Convert.ToString(r["Descripcion"]);
            var icono = (string)r["Icono"];
            if (ddlIcono.Items.FindByValue(icono) == null) ddlIcono.Items.Add(new ListItem(icono, icono));
            ddlIcono.SelectedValue = icono;
            litTituloCategoria.Text = "Editar categoria";
            btnNuevaCategoria.Visible = true;
        }

        protected void btnNuevaCategoria_Click(object sender, EventArgs e) { LimpiarCategoria(); }

        private void LimpiarCategoria()
        {
            hfIdCategoria.Value = "";
            txtCatNombre.Text = txtCatDescripcion.Text = "";
            ddlIcono.SelectedIndex = 0;
            litTituloCategoria.Text = "Nueva categoria";
            btnNuevaCategoria.Visible = false;
        }

        protected void btnGuardarCategoria_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;
            var icono = ddlIcono.SelectedValue;
            if (!System.Text.RegularExpressions.Regex.IsMatch(icono, "^bi-[a-z0-9-]{1,36}$")) icono = "bi-controller";
            try
            {
                int id;
                var nombre = txtCatNombre.Text.Trim();
                var desc = string.IsNullOrWhiteSpace(txtCatDescripcion.Text) ? null : txtCatDescripcion.Text.Trim();
                if (int.TryParse(hfIdCategoria.Value, out id) && id > 0)
                {
                    Db.Ejecutar("UPDATE dbo.Categoria SET Nombre = @n, Descripcion = @d, Icono = @i WHERE IdCategoria = @id",
                        Db.P("@n", nombre), Db.P("@d", desc), Db.P("@i", icono), Db.P("@id", id));
                    Aviso("Categoria actualizada.");
                }
                else
                {
                    Db.Ejecutar("INSERT INTO dbo.Categoria (Nombre, Descripcion, Icono) VALUES (@n, @d, @i)",
                        Db.P("@n", nombre), Db.P("@d", desc), Db.P("@i", icono));
                    Aviso("Categoria creada.");
                }
                LimpiarCategoria();
                Cargar();
            }
            catch (Exception ex) { MostrarError(ex); }
        }
    }
}
