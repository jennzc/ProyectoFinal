using System.Configuration;
using System.Data.SqlClient;

namespace ProyectoFinal.CapaDatos
{
    public class Conexion
    {
        public static SqlConnection ObtenerConexion()
        {
            string cadena = ConfigurationManager.ConnectionStrings["cnProyecto"].ConnectionString;
            return new SqlConnection(cadena);
        }
    }
}