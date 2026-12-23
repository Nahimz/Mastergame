using System;
using System.Configuration;
using System.Globalization;

namespace MasterGame.Datos
{
    public static class Fmt
    {
        private static readonly CultureInfo Pe = CultureInfo.GetCultureInfo("es-PE");

        public static string Soles(object valor)
        {
            if (valor == null || valor == DBNull.Value) return "S/ 0.00";
            return "S/ " + Convert.ToDecimal(valor).ToString("#,##0.00", CultureInfo.InvariantCulture);
        }

        public static string Fecha(object valor)
        {
            if (valor == null || valor == DBNull.Value) return "";
            return Convert.ToDateTime(valor).ToString("dd/MM/yyyy");
        }

        public static string FechaLarga(object valor)
        {
            if (valor == null || valor == DBNull.Value) return "";
            var s = Convert.ToDateTime(valor).ToString("dddd d 'de' MMMM", Pe);
            return char.ToUpper(s[0]) + s.Substring(1);
        }

        public static string FechaHora(object valor)
        {
            if (valor == null || valor == DBNull.Value) return "";
            return Convert.ToDateTime(valor).ToString("dd/MM/yyyy HH:mm");
        }

        public static string Hora(object valor)
        {
            if (valor == null || valor == DBNull.Value) return "";
            if (valor is TimeSpan) return ((TimeSpan)valor).ToString(@"hh\:mm");
            return Convert.ToDateTime(valor).ToString("HH:mm");
        }

        public static string Dia(object valor) { return Convert.ToDateTime(valor).ToString("dd"); }
        public static string Mes(object valor) { return Convert.ToDateTime(valor).ToString("MMM", Pe).TrimEnd('.').ToUpperInvariant(); }

        public static string Num(object valor)
        {
            if (valor == null || valor == DBNull.Value) return "0";
            return Convert.ToDecimal(valor).ToString("0.##", CultureInfo.InvariantCulture);
        }

        public static string ClaseEstado(object estado)
        {
            switch (Convert.ToString(estado))
            {
                case "Pendiente": return "tag tag-amber";
                case "Confirmada": return "tag tag-green";
                case "Finalizada": return "tag tag-blue";
                case "Cancelada": return "tag tag-muted";
                case "Disponible": return "tag tag-green";
                case "Mantenimiento": return "tag tag-amber";
                case "Baja": return "tag tag-muted";
                default: return "tag";
            }
        }

        public static string NumeroBoleta(object idReserva)
        {
            return "B001-" + Convert.ToInt32(idReserva).ToString("D6");
        }

        public static decimal CostoDelivery
        {
            get { return decimal.Parse(ConfigurationManager.AppSettings["CostoDelivery"] ?? "10", CultureInfo.InvariantCulture); }
        }

        public static decimal TasaIgv
        {
            get { return decimal.Parse(ConfigurationManager.AppSettings["IGV"] ?? "0.18", CultureInfo.InvariantCulture); }
        }

        public static bool TryDecimal(string texto, out decimal valor)
        {
            texto = (texto ?? "").Trim().Replace(",", ".");
            return decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out valor);
        }

        public static bool TryFecha(string texto, out DateTime fecha)
        {
            return DateTime.TryParseExact((texto ?? "").Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha);
        }

        public static string FechaInput(object valor)
        {
            if (valor == null || valor == DBNull.Value) return "";
            return Convert.ToDateTime(valor).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }
    }
}
