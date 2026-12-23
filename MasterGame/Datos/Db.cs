using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace MasterGame.Datos
{
    public static class Db
    {
        private static string Cadena
        {
            get { return ConfigurationManager.ConnectionStrings["MasterGame"].ConnectionString; }
        }

        public static SqlParameter P(string nombre, object valor)
        {
            return new SqlParameter(nombre, valor ?? DBNull.Value);
        }

        private static SqlCommand Crear(SqlConnection cn, string sql, CommandType tipo, SqlParameter[] ps)
        {
            var cmd = new SqlCommand(sql, cn) { CommandType = tipo, CommandTimeout = 30 };
            if (ps != null) cmd.Parameters.AddRange(ps);
            return cmd;
        }

        private static DataTable Llenar(string sql, CommandType tipo, SqlParameter[] ps)
        {
            using (var cn = new SqlConnection(Cadena))
            using (var cmd = Crear(cn, sql, tipo, ps))
            using (var da = new SqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable Tabla(string sql, params SqlParameter[] ps)
        {
            return Llenar(sql, CommandType.Text, ps);
        }

        public static DataTable Sp(string procedimiento, params SqlParameter[] ps)
        {
            return Llenar(procedimiento, CommandType.StoredProcedure, ps);
        }

        public static object Escalar(string sql, params SqlParameter[] ps)
        {
            using (var cn = new SqlConnection(Cadena))
            using (var cmd = Crear(cn, sql, CommandType.Text, ps))
            {
                cn.Open();
                var r = cmd.ExecuteScalar();
                return r == DBNull.Value ? null : r;
            }
        }

        public static object SpEscalar(string procedimiento, params SqlParameter[] ps)
        {
            using (var cn = new SqlConnection(Cadena))
            using (var cmd = Crear(cn, procedimiento, CommandType.StoredProcedure, ps))
            {
                cn.Open();
                var r = cmd.ExecuteScalar();
                return r == DBNull.Value ? null : r;
            }
        }

        public static int Ejecutar(string sql, params SqlParameter[] ps)
        {
            using (var cn = new SqlConnection(Cadena))
            using (var cmd = Crear(cn, sql, CommandType.Text, ps))
            {
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int SpEjecutar(string procedimiento, params SqlParameter[] ps)
        {
            using (var cn = new SqlConnection(Cadena))
            using (var cmd = Crear(cn, procedimiento, CommandType.StoredProcedure, ps))
            {
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static void EnTransaccion(Action<SqlConnection, SqlTransaction> trabajo)
        {
            using (var cn = new SqlConnection(Cadena))
            {
                cn.Open();
                using (var tx = cn.BeginTransaction())
                {
                    try
                    {
                        trabajo(cn, tx);
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public static string MensajeError(Exception ex)
        {
            var sql = ex as SqlException;
            if (sql != null && sql.Number >= 50000) return sql.Message;
            if (sql != null && (sql.Number == 2627 || sql.Number == 2601)) return "Ya existe un registro con esos datos.";
            if (sql != null && sql.Number == 547) return "La operacion no se puede realizar porque el registro esta en uso o los datos no son validos.";
            System.Diagnostics.Trace.TraceError(ex.ToString());
            return "Ocurrio un error inesperado. Intentalo nuevamente.";
        }
    }
}
