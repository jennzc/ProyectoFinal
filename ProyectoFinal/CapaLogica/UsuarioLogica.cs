using System;
using System.Data;
using System.Data.SqlClient;
using ProyectoFinal.CapaDatos;

namespace ProyectoFinal.CapaLogica
{
    public class UsuarioLogica
    {
        public DataTable Listar()
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlDataAdapter da = new SqlDataAdapter("ListarUsuarios", cn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                DataTable tabla = new DataTable();
                da.Fill(tabla);
                return tabla;
            }
        }

        public Usuario Consultar(int id)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("consultarUsuario", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UsuarioID", id);
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                Usuario u = null;
                if (dr.Read())
                {
                    u = new Usuario();
                    u.UsuarioID = Convert.ToInt32(dr["UsuarioID"]);
                    u.Nombre = dr["Nombre"].ToString();
                    u.CorreoElectronico = dr["CorreoElectronico"].ToString();
                    u.Telefono = dr["Telefono"].ToString();
                    u.Clave = dr["Clave"].ToString();
                }
                return u;
            }
        }

        public bool Agregar(Usuario u)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("ingresarUsuario", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", u.Nombre);
                cmd.Parameters.AddWithValue("@CorreoElectronico", u.CorreoElectronico);
                cmd.Parameters.AddWithValue("@Telefono", u.Telefono);
                cmd.Parameters.AddWithValue("@Clave", u.Clave);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Modificar(Usuario u)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("modificarUsuario", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UsuarioID", u.UsuarioID);
                cmd.Parameters.AddWithValue("@Nombre", u.Nombre);
                cmd.Parameters.AddWithValue("@CorreoElectronico", u.CorreoElectronico);
                cmd.Parameters.AddWithValue("@Telefono", u.Telefono);
                cmd.Parameters.AddWithValue("@Clave", u.Clave);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Borrar(int id)
        {
            try
            {
                using (SqlConnection cn = Conexion.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("borrarUsuario", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UsuarioID", id);
                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException)
            {
                // pasa cuando el usuario tiene equipos
                return false;
            }
        }

        public bool ExisteCorreo(string correo)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("existeCorreo", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CorreoElectronico", correo);
                cn.Open();
                int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
                return cantidad > 0;
            }
        }

        // devuelve el usuario si los datos son correctos, si no devuelve null
        public Usuario Validar(string correo, string clave)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("validarLogin", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CorreoElectronico", correo);
                cmd.Parameters.AddWithValue("@Clave", clave);
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                Usuario u = null;
                if (dr.Read())
                {
                    u = new Usuario();
                    u.UsuarioID = Convert.ToInt32(dr["UsuarioID"]);
                    u.Nombre = dr["Nombre"].ToString();
                }
                return u;
            }
        }
    }
}