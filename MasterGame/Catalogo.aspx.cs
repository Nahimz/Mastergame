using System;
using MasterGame.Datos;

namespace MasterGame
{
    public partial class Catalogo : PaginaBase
    {
        protected int IdCategoria;

        protected void Page_Load(object sender, EventArgs e)
        {
            IdCategoria = QueryInt("cat");
            if (!IsPostBack)
            {
                txtBuscar.Text = Request.QueryString["q"] ?? "";
                Cargar();
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            var url = "~/Catalogo.aspx?q=" + Server.UrlEncode(txtBuscar.Text.Trim());
            if (IdCategoria > 0) url += "&cat=" + IdCategoria;
            Response.Redirect(url, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void Cargar()
        {
            try
            {
                rptCategorias.DataSource = Db.Tabla("SELECT IdCategoria, Nombre, Icono FROM dbo.Categoria ORDER BY IdCategoria");
                rptCategorias.DataBind();

                var texto = (Request.QueryString["q"] ?? "").Trim();
                var dt = Db.Tabla(@"SELECT IdEquipo, Nombre, Descripcion, Categoria, Icono, PrecioHora, Stock,
                            CASE WHEN StockDisponibleHoy < 0 THEN 0 ELSE StockDisponibleHoy END AS StockDisponibleHoy, Estado
                        FROM dbo.vw_DisponibilidadEquipos
                        WHERE Estado <> 'Baja'
                          AND (@cat = 0 OR IdCategoria = @cat)
                          AND (@q = '' OR Nombre LIKE '%' + @q + '%' OR Descripcion LIKE '%' + @q + '%')
                        ORDER BY CASE WHEN Estado = 'Disponible' THEN 0 ELSE 1 END, IdCategoria, Nombre",
                    Db.P("@cat", IdCategoria), Db.P("@q", texto));
                rptEquipos.DataSource = dt;
                rptEquipos.DataBind();
                phVacio.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex) { MostrarError(ex); }
        }
    }
}
