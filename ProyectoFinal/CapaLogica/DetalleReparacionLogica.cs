using System;
using System.Data;
using System.Data.SqlClient;
using ProyectoFinal.CapaDatos;

namespace ProyectoFinal.CapaLogica
{
    public class DetalleReparacionLogica
    {
        public DataTable Listar()
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlDataAdapter da = new SqlDataAdapter("ListarDetallesReparacion", cn))
            {
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                DataTable tabla = new DataTable();
                da.Fill(tabla);
                return tabla;
            }
        }

        public DetalleReparacion Consultar(int id)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("consultarDetalleReparacion", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DetalleID", id);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read()) return null;
                    DetalleReparacion item = new DetalleReparacion();
                    item.DetalleID = Convert.ToInt32(dr["DetalleID"]);
                    item.ReparacionID = Convert.ToInt32(dr["ReparacionID"]);
                    item.Descripcion = dr["Descripcion"] == DBNull.Value ? "" : dr["Descripcion"].ToString();
                    item.FechaInicio = Convert.ToDateTime(dr["FechaInicio"]);
                    item.FechaFin = dr["FechaFin"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["FechaFin"]);
                    return item;
                }
            }
        }

        public bool Agregar(DetalleReparacion item)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("ingresarDetalleReparacion", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ReparacionID", item.ReparacionID);
                cmd.Parameters.AddWithValue("@Descripcion", item.Descripcion);
                cmd.Parameters.AddWithValue("@FechaInicio", item.FechaInicio);
                cmd.Parameters.Add("@FechaFin", SqlDbType.DateTime).Value = (object)item.FechaFin ?? DBNull.Value;
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Modificar(DetalleReparacion item)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("modificarDetalleReparacion", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DetalleID", item.DetalleID);
                cmd.Parameters.AddWithValue("@ReparacionID", item.ReparacionID);
                cmd.Parameters.AddWithValue("@Descripcion", item.Descripcion);
                cmd.Parameters.AddWithValue("@FechaInicio", item.FechaInicio);
                cmd.Parameters.Add("@FechaFin", SqlDbType.DateTime).Value = (object)item.FechaFin ?? DBNull.Value;
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Borrar(int id)
        {
            try
            {
                using (SqlConnection cn = Conexion.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand("borrarDetalleReparacion", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DetalleID", id);
                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException) { return false; }
        }
    }
}
