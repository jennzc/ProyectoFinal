using System;
using System.Data;
using System.Data.SqlClient;
using ProyectoFinal.CapaDatos;

namespace ProyectoFinal.CapaLogica
{
    public class TecnicoLogica
    {
        public DataTable Listar()
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlDataAdapter da = new SqlDataAdapter("ListarTecnicos", cn))
            {
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                DataTable tabla = new DataTable();
                da.Fill(tabla);
                return tabla;
            }
        }

        public Tecnico Consultar(int id)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("consultarTecnico", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TecnicoID", id);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read()) return null;
                    Tecnico item = new Tecnico();
                    item.TecnicoID = Convert.ToInt32(dr["TecnicoID"]);
                    item.Nombre = dr["Nombre"] == DBNull.Value ? "" : dr["Nombre"].ToString();
                    item.Especialidad = dr["Especialidad"] == DBNull.Value ? "" : dr["Especialidad"].ToString();
                    return item;
                }
            }
        }

        public bool Agregar(Tecnico item)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("ingresarTecnico", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", item.Nombre);
                cmd.Parameters.AddWithValue("@Especialidad", item.Especialidad);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Modificar(Tecnico item)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("modificarTecnico", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TecnicoID", item.TecnicoID);
                cmd.Parameters.AddWithValue("@Nombre", item.Nombre);
                cmd.Parameters.AddWithValue("@Especialidad", item.Especialidad);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Borrar(int id)
        {
            try
            {
                using (SqlConnection cn = Conexion.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand("borrarTecnico", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TecnicoID", id);
                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException) { return false; }
        }
    }
}
