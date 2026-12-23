using System;
using System.Collections.Generic;
using System.Data;
using System.Web;

namespace MasterGame.Datos
{
    public static class Roles
    {
        public const string Cliente = "Cliente";
        public const string Trabajador = "Trabajador";
        public const string Administrador = "Administrador";
    }

    public static class Permisos
    {
        public const string Reservas = "reservas";
        public const string Pagos = "pagos";
        public const string Boletas = "boletas";
        public const string Equipos = "equipos";
        public const string Eventos = "eventos";
        public const string Reportes = "reportes";
    }

    [Serializable]
    public class UsuarioSesion
    {
        private const string Clave = "MG_Usuario";

        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public string NombreCompleto { get; set; }
        public string Rol { get; set; }
        public HashSet<string> ListaPermisos { get; set; }

        public bool EsAdmin { get { return Rol == Roles.Administrador; } }
        public bool EsTrabajador { get { return Rol == Roles.Trabajador; } }
        public bool EsCliente { get { return Rol == Roles.Cliente; } }
        public bool EsPersonal { get { return EsAdmin || EsTrabajador; } }

        public string Iniciales
        {
            get
            {
                var partes = (NombreCompleto ?? NombreUsuario ?? "?").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                var s = partes.Length > 0 ? partes[0].Substring(0, 1) : "?";
                if (partes.Length > 1) s += partes[1].Substring(0, 1);
                return s.ToUpperInvariant();
            }
        }

        public bool Tiene(string permiso)
        {
            if (EsAdmin) return true;
            return EsTrabajador && ListaPermisos != null && ListaPermisos.Contains(permiso);
        }

        public static UsuarioSesion Actual
        {
            get
            {
                var ctx = HttpContext.Current;
                return ctx == null || ctx.Session == null ? null : ctx.Session[Clave] as UsuarioSesion;
            }
        }

        public static void Guardar(UsuarioSesion u)
        {
            HttpContext.Current.Session[Clave] = u;
        }

        public static void Cerrar()
        {
            var s = HttpContext.Current.Session;
            s.Clear();
            s.Abandon();
        }

        public static UsuarioSesion Cargar(int idUsuario)
        {
            var dt = Db.Tabla("SELECT IdUsuario, NombreUsuario, NombreCompleto, Rol FROM dbo.Usuario WHERE IdUsuario = @id AND Activo = 1",
                Db.P("@id", idUsuario));
            if (dt.Rows.Count == 0) return null;
            var r = dt.Rows[0];
            var u = new UsuarioSesion
            {
                IdUsuario = (int)r["IdUsuario"],
                NombreUsuario = (string)r["NombreUsuario"],
                NombreCompleto = (string)r["NombreCompleto"],
                Rol = (string)r["Rol"],
                ListaPermisos = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            };
            foreach (DataRow p in Db.Tabla("SELECT Codigo FROM dbo.UsuarioPermiso WHERE IdUsuario = @id", Db.P("@id", idUsuario)).Rows)
                u.ListaPermisos.Add((string)p["Codigo"]);
            return u;
        }
    }
}
