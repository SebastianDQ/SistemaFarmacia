using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using CapaDeDatos;

namespace CapaDeDatos
{
    public class CDCategoria
    {
        public int Idcategoria { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Buscar { get; set; }

        public DataTable Listar()
        {
            DataTable resul = new DataTable("Categoria");
            SqlConnection conexion = new SqlConnection();
            try
            {
                conexion.ConnectionString = Conexion.Cn;
                SqlCommand Cmd = new SqlCommand("splistar_categoria", conexion);
                Cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter SqlDat = new SqlDataAdapter(Cmd);
                SqlDat.Fill(resul);
            }
            catch (Exception ex)
            {
                resul = null;
                throw ex;
            }
            return resul;
        }
        public string Guardar(CDCategoria cat)
        {
            string resul = "";
            SqlConnection conexion = new SqlConnection();
            try
            {
                conexion.ConnectionString = Conexion.Cn;
                conexion.Open();
                SqlCommand Cmd = new SqlCommand("spguardar_categoria", conexion);
                Cmd.CommandType = CommandType.StoredProcedure;

                // Si tu SP de categoría genera el ID automáticamente:
                Cmd.Parameters.AddWithValue("@nombre", cat.Nombre);
                Cmd.Parameters.AddWithValue("@descripcion", cat.Descripcion);

                resul = Cmd.ExecuteNonQuery() == 1 ? "OK" : "No se pudo insertar el registro";
            }
            catch (Exception ex)
            {
                resul = ex.Message;
            }
            finally
            {
                if (conexion.State == ConnectionState.Open) conexion.Close();
            }
            return resul;
        }

        public string Editar(CDCategoria cat)
        {
            string resul = "";
            SqlConnection conexion = new SqlConnection();
            try
            {
                conexion.ConnectionString = Conexion.Cn;
                conexion.Open();
                SqlCommand Cmd = new SqlCommand("speditar_categoria", conexion);
                Cmd.CommandType = CommandType.StoredProcedure;

                Cmd.Parameters.AddWithValue("@idcategoria", cat.Idcategoria);
                Cmd.Parameters.AddWithValue("@nombre", cat.Nombre);
                Cmd.Parameters.AddWithValue("@descripcion", cat.Descripcion);

                resul = Cmd.ExecuteNonQuery() == 1 ? "OK" : "No se pudo actualizar";
            }
            catch (Exception ex)
            {
                resul = ex.Message;
            }
            finally
            {
                if (conexion.State == ConnectionState.Open) conexion.Close();
            }
            return resul;
        }

        public string Eliminar(CDCategoria cat)
        {
            string resul = "";
            SqlConnection conexion = new SqlConnection();
            try
            {
                conexion.ConnectionString = Conexion.Cn;
                conexion.Open();
                SqlCommand Cmd = new SqlCommand("speliminar_categoria", conexion);
                Cmd.CommandType = CommandType.StoredProcedure;
                Cmd.Parameters.AddWithValue("@idcategoria", cat.Idcategoria);

                resul = Cmd.ExecuteNonQuery() == 1 ? "OK" : "No se pudo eliminar";
            }
            catch (Exception ex)
            {
                resul = ex.Message;
            }
            finally
            {
                if (conexion.State == ConnectionState.Open) conexion.Close();
            }
            return resul;
        }
    }
}
