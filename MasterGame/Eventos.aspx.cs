using System;
using System.Web;
using System.Web.UI.WebControls;
using MasterGame.Datos;

namespace MasterGame
{
    public partial class Eventos : PaginaBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) Cargar();
        }

        private void Cargar()
        {
            try
            {
                var dt = Db.Tabla(@"SELECT IdEvento, Nombre, Descripcion, Tipo, FechaEvento, HoraInicio, Lugar, Cupo, PrecioEntrada, Inscritos, CuposDisponibles
                        FROM dbo.vw_EventosResumen
                        WHERE Activo = 1 AND FechaEvento >= CAST(GETDATE() AS DATE)
                        ORDER BY FechaEvento, HoraInicio");
                rptEventos.DataSource = dt;
                rptEventos.DataBind();
                phVacio.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        protected string Porcentaje(object inscritos, object cupo)
        {
            var c = Convert.ToDecimal(cupo);
            if (c <= 0) return "0";
            var p = Math.Min(100m, Convert.ToDecimal(inscritos) * 100m / c);
            return p.ToString("0", System.Globalization.CultureInfo.InvariantCulture);
        }

        protected void rptEventos_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Inscribir") return;
            var u = Usuario;
            if (u == null)
            {
                Response.Redirect("~/Login.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.RawUrl), false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (!u.EsCliente) { Aviso("Las entradas se separan desde una cuenta de cliente.", "info"); Cargar(); return; }

            int entradas;
            var txt = (TextBox)e.Item.FindControl("txtEntradas");
            if (!int.TryParse(txt.Text, out entradas)) entradas = 0;
            try
            {
                Db.Sp("dbo.sp_InscribirEvento",
                    Db.P("@IdEvento", Convert.ToInt32(e.CommandArgument)),
                    Db.P("@IdUsuario", u.IdUsuario),
                    Db.P("@Entradas", entradas));
                Flash("Listo. Separaste " + entradas + (entradas == 1 ? " entrada." : " entradas."));
                Response.Redirect("~/Cliente/MisEventos.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex) { MostrarError(ex); Cargar(); }
        }
    }
}
