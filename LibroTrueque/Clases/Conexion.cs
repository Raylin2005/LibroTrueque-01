using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace LibroTrueque
{
    public static class Conexion
    {
        private static string Cadena
        {
            get { return ConfigurationManager.ConnectionStrings["CadenaConexion"].ConnectionString; }
        }

        // SELECT: devuelve las filas
        public static DataTable Consultar(string sql, params SqlParameter[] parametros)
        {
            using (SqlConnection con = new SqlConnection(Cadena))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddRange(parametros);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // INSERT / UPDATE / DELETE
        public static int Ejecutar(string sql, params SqlParameter[] parametros)
        {
            using (SqlConnection con = new SqlConnection(Cadena))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parametros);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
