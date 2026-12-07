using System;
using System.Data;
using System.Data.SqlClient;
using ProyectoFinal.CapaDatos;

namespace ProyectoFinal.CapaLogica
{
    public class ReparacionLogica
    {
        public DataTable Listar()
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlDataAdapter da = new SqlDataAdapter("ListarReparaciones", cn))
            {
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                DataTable tabla = new DataTable();
                da.Fill(tabla);
                return tabla;
            }
        }

        public Reparacion Consultar(int id)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("consultarReparacion", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ReparacionID", id);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read()) return null;
                    Reparacion item = new Reparacion();
                    item.ReparacionID = Convert.ToInt32(dr["ReparacionID"]);
                    item.EquipoID = Convert.ToInt32(dr["EquipoID"]);
                    item.FechaSolicitud = Convert.ToDateTime(dr["FechaSolicitud"]);
                    item.Estado = dr["Estado"] == DBNull.Value ? "" : dr["Estado"].ToString();
                    return item;
                }
            }
        }

        public bool Agregar(Reparacion item)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("ingresarReparacion", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EquipoID", item.EquipoID);
                cmd.Parameters.AddWithValue("@FechaSolicitud", item.FechaSolicitud);
                cmd.Parameters.AddWithValue("@Estado", item.Estado);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Modificar(Reparacion item)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("modificarReparacion", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ReparacionID", item.ReparacionID);
                cmd.Parameters.AddWithValue("@EquipoID", item.EquipoID);
                cmd.Parameters.AddWithValue("@FechaSolicitud", item.FechaSolicitud);
                cmd.Parameters.AddWithValue("@Estado", item.Estado);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Borrar(int id)
        {
            try
            {
                using (SqlConnection cn = Conexion.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand("borrarReparacion", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ReparacionID", id);
                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException) { return false; }
        }
    }
}
