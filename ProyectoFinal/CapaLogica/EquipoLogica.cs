using System;
using System.Data;
using System.Data.SqlClient;
using ProyectoFinal.CapaDatos;

namespace ProyectoFinal.CapaLogica
{
    public class EquipoLogica
    {
        public DataTable Listar()
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlDataAdapter da = new SqlDataAdapter("ListarEquiposConUsuario", cn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                DataTable tabla = new DataTable();
                da.Fill(tabla);
                return tabla;
            }
        }

        public Equipo Consultar(int id)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("consultarEquipo", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EquipoID", id);
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                Equipo e = null;
                if (dr.Read())
                {
                    e = new Equipo();
                    e.EquipoID = Convert.ToInt32(dr["EquipoID"]);
                    e.TipoEquipo = dr["TipoEquipo"].ToString();
                    e.Modelo = dr["Modelo"].ToString();
                    e.UsuarioID = Convert.ToInt32(dr["UsuarioID"]);
                }
                return e;
            }
        }

        public bool Agregar(Equipo e)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("ingresarEquipo", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TipoEquipo", e.TipoEquipo);
                cmd.Parameters.AddWithValue("@Modelo", e.Modelo);
                cmd.Parameters.AddWithValue("@UsuarioID", e.UsuarioID);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Modificar(Equipo e)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("modificarEquipo", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EquipoID", e.EquipoID);
                cmd.Parameters.AddWithValue("@TipoEquipo", e.TipoEquipo);
                cmd.Parameters.AddWithValue("@Modelo", e.Modelo);
                cmd.Parameters.AddWithValue("@UsuarioID", e.UsuarioID);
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
                    SqlCommand cmd = new SqlCommand("borrarEquipo", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EquipoID", id);
                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException)
            {
                // pasa cuando el equipo ya tiene reparaciones
                return false;
            }
        }
    }
}