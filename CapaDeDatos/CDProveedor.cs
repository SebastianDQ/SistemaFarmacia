using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace CapaDeDatos
{
    public class CDProveedor
    {
        public int IdProveedor { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string Direccion { get; set; }
        public string RFC { get; set; }

        public DataTable Mostrar()
        {
            DataTable DtResultado = new DataTable("Proveedor");
            SqlConnection SqlCon = new SqlConnection(Conexion.Cn);
            try
            {
                SqlCommand SqlCmd = new SqlCommand("spmostrar_proveedor", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter SqlDat = new SqlDataAdapter(SqlCmd);
                SqlDat.Fill(DtResultado);
            }
            catch { DtResultado = null; }
            return DtResultado;
        }

        public string Insertar(CDProveedor Proveedor)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection(Conexion.Cn);
            try
            {
                SqlCon.Open();
                SqlCommand SqlCmd = new SqlCommand("spinsertar_proveedor", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;
                SqlCmd.Parameters.AddWithValue("@nombre", Proveedor.Nombre);
                SqlCmd.Parameters.AddWithValue("@telefono", Proveedor.Telefono);
                SqlCmd.Parameters.AddWithValue("@correo", Proveedor.Correo);
                SqlCmd.Parameters.AddWithValue("@direccion", Proveedor.Direccion);
                SqlCmd.Parameters.AddWithValue("@rfc", Proveedor.RFC);
                rpta = SqlCmd.ExecuteNonQuery() == 1 ? "OK" : "Error al insertar";
            }
            catch (Exception ex) { rpta = ex.Message; }
            finally { if (SqlCon.State == ConnectionState.Open) SqlCon.Close(); }
            return rpta;
        }
    }
}
