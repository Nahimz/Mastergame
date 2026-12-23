using System;
using System.Web;
using System.Web.UI;
using MasterGame.Datos;

namespace MasterGame
{
    public partial class Salir : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UsuarioSesion.Cerrar();
            var c = new HttpCookie("ASP.NET_SessionId", "") { Expires = DateTime.Now.AddDays(-1), HttpOnly = true };
            Response.Cookies.Add(c);
            Response.Redirect("~/Default.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
