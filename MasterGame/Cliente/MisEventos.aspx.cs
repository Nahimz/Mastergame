using System;
using System.Web.UI.WebControls;
using MasterGame.Datos;

namespace MasterGame.Cliente
{
    public partial class MisEventos : PaginaBase
    {
        protected override string[] RolesPermitidos { get { return new[] { Roles.Cliente }; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) Cargar();
        }

        private void Cargar()
        {
            try
            {
                var dt = Db.Tabla(@"SELECT i.IdInscripcion, ev.Nombre AS Evento, ev.Tipo, ev.FechaEvento, ev.HoraInicio, ev.Lugar,
                                           i.Entradas, i.Total, i.Estado
                                    FROM dbo.InscripcionEvento i
                                    INNER JOIN dbo.Evento ev ON ev.IdEvento = i.IdEvento
                                    WHERE i.IdUsuario = @u
                                    ORDER BY ev.FechaEvento DESC, i.IdInscripcion DESC",
                    Db.P("@u", Usuario.IdUsuario));
                rptInscripciones.DataSource = dt;
                rptInscripciones.DataBind();
                phVacio.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        protected void rptInscripciones_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Cancelar") return;
            try
            {
                Db.SpEjecutar("dbo.sp_CancelarInscripcion",
                    Db.P("@IdInscripcion", Convert.ToInt32(e.CommandArgument)),
                    Db.P("@IdUsuario", Usuario.IdUsuario));
                Aviso("Inscripcion cancelada.");
            }
            catch (Exception ex) { MostrarError(ex); }
            Cargar();
        }
    }
}
