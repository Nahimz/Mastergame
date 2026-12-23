using System;
using System.Security.Cryptography;
using System.Text;

namespace MasterGame.Datos
{
    public static class Seguridad
    {
        public static string GenerarSal()
        {
            var bytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(bytes);
            return AHex(bytes);
        }

        public static string Hash(string sal, string password)
        {
            using (var sha = SHA256.Create())
            {
                return AHex(sha.ComputeHash(Encoding.UTF8.GetBytes(sal + password)));
            }
        }

        public static bool Verificar(string password, string sal, string hashGuardado)
        {
            if (string.IsNullOrEmpty(sal) || string.IsNullOrEmpty(hashGuardado)) return false;
            var calculado = Encoding.ASCII.GetBytes(Hash(sal, password));
            var guardado = Encoding.ASCII.GetBytes(hashGuardado.ToUpperInvariant());
            if (calculado.Length != guardado.Length) return false;
            int dif = 0;
            for (int i = 0; i < calculado.Length; i++) dif |= calculado[i] ^ guardado[i];
            return dif == 0;
        }

        public static string ValidarPassword(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8) return "La contrasena debe tener al menos 8 caracteres.";
            bool letra = false, numero = false;
            foreach (var c in password) { if (char.IsLetter(c)) letra = true; if (char.IsDigit(c)) numero = true; }
            if (!letra || !numero) return "La contrasena debe combinar letras y numeros.";
            return null;
        }

        private static string AHex(byte[] bytes)
        {
            var sb = new StringBuilder(bytes.Length * 2);
            foreach (var b in bytes) sb.Append(b.ToString("X2"));
            return sb.ToString();
        }

        public static bool EsUrlLocal(string url)
        {
            if (string.IsNullOrEmpty(url)) return false;
            if (url.StartsWith("~/")) return true;
            return url.StartsWith("/") && !url.StartsWith("//") && !url.StartsWith("/\\");
        }
    }
}
