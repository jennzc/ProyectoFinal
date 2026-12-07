using System;
using System.Data;
using System.Data.SqlClient;
using ProyectoFinal.CapaDatos;

namespace ProyectoFinal.CapaLogica
{
    public class AsignacionLogica
    {
        public DataTable Listar()
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlDataAdapter da = new SqlDataAdapter("ListarAsignaciones", cn))
            {
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                DataTable tabla = new DataTable();
                da.Fill(tabla);
                return tabla;
            }
        }

        public Asignacion Consultar(int id)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("consultarAsignacion", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AsignacionID", id);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read()) return null;
                    Asignacion item = new Asignacion();
                    item.AsignacionID = Convert.ToInt32(dr["AsignacionID"]);
                    item.ReparacionID = Convert.ToInt32(dr["ReparacionID"]);
                    item.TecnicoID = Convert.ToInt32(dr["TecnicoID"]);
                    item.FechaAsignacion = Convert.ToDateTime(dr["FechaAsignacion"]);
                    return item;
                }
            }
        }

        public bool Agregar(Asignacion item)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("ingresarAsignacion", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ReparacionID", item.ReparacionID);
                cmd.Parameters.AddWithValue("@TecnicoID", item.TecnicoID);
                cmd.Parameters.AddWithValue("@FechaAsignacion", item.FechaAsignacion);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Modificar(Asignacion item)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("modificarAsignacion", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AsignacionID", item.AsignacionID);
                cmd.Parameters.AddWithValue("@ReparacionID", item.ReparacionID);
                cmd.Parameters.AddWithValue("@TecnicoID", item.TecnicoID);
                cmd.Parameters.AddWithValue("@FechaAsignacion", item.FechaAsignacion);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Borrar(int id)
        {
            try
            {
                using (SqlConnection cn = Conexion.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand("borrarAsignacion", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AsignacionID", id);
                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException) { return false; }
        }
    }
}
