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
        // Propiedades (Esto actúa como tu Entidad en este modelo)
        public int IdProveedor { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string Direccion { get; set; }
        public string RFC { get; set; }

        // METODO MOSTRAR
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

        // METODO INSERTAR
        public string Insertar(CDProveedor Proveedor)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection(Conexion.Cn);
            try
            {
                SqlCon.Open();
                SqlCommand SqlCmd = new SqlCommand("spinsertar_proveedor", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;
                // NOTA: No enviamos ID porque es IDENTITY (Auto-incremental)
                SqlCmd.Parameters.Add("@nombre", SqlDbType.NVarChar, 100).Value = Proveedor.Nombre;
                SqlCmd.Parameters.Add("@telefono", SqlDbType.NVarChar, 20).Value = Proveedor.Telefono;
                SqlCmd.Parameters.Add("@correo", SqlDbType.NVarChar, 100).Value = Proveedor.Correo;
                SqlCmd.Parameters.Add("@direccion", SqlDbType.NVarChar, 150).Value = Proveedor.Direccion;
                SqlCmd.Parameters.Add("@rfc", SqlDbType.NVarChar, 13).Value = Proveedor.RFC;

                rpta = SqlCmd.ExecuteNonQuery() == 1 ? "OK" : "NO se Ingreso el Registro";
            }
            catch (Exception ex) { rpta = ex.Message; }
            finally { if (SqlCon.State == ConnectionState.Open) SqlCon.Close(); }
            return rpta;
        }

        // METODO EDITAR (Nuevo)
        public string Editar(CDProveedor Proveedor)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection(Conexion.Cn);
            try
            {
                SqlCon.Open();
                SqlCommand SqlCmd = new SqlCommand("speditar_proveedor", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;

                SqlCmd.Parameters.Add("@id_proveedor", SqlDbType.Int).Value = Proveedor.IdProveedor;
                SqlCmd.Parameters.Add("@nombre", SqlDbType.NVarChar, 100).Value = Proveedor.Nombre;
                SqlCmd.Parameters.Add("@telefono", SqlDbType.NVarChar, 20).Value = Proveedor.Telefono;
                SqlCmd.Parameters.Add("@correo", SqlDbType.NVarChar, 100).Value = Proveedor.Correo;
                SqlCmd.Parameters.Add("@direccion", SqlDbType.NVarChar, 150).Value = Proveedor.Direccion;
                SqlCmd.Parameters.Add("@rfc", SqlDbType.NVarChar, 13).Value = Proveedor.RFC;

                rpta = SqlCmd.ExecuteNonQuery() == 1 ? "OK" : "NO se Actualizo el Registro";
            }
            catch (Exception ex) { rpta = ex.Message; }
            finally { if (SqlCon.State == ConnectionState.Open) SqlCon.Close(); }
            return rpta;
        }

        // METODO ELIMINAR (Nuevo)
        public string Eliminar(CDProveedor Proveedor)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection(Conexion.Cn);
            try
            {
                SqlCon.Open();
                SqlCommand SqlCmd = new SqlCommand("speliminar_proveedor", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;

                SqlCmd.Parameters.Add("@id_proveedor", SqlDbType.Int).Value = Proveedor.IdProveedor;

                rpta = SqlCmd.ExecuteNonQuery() == 1 ? "OK" : "NO se Elimino el Registro";
            }
            catch (Exception ex) { rpta = ex.Message; }
            finally { if (SqlCon.State == ConnectionState.Open) SqlCon.Close(); }
            return rpta;
        }

        // METODOS BUSCAR (Nuevos)
        public DataTable BuscarNombre(string textobuscar)
        {
            DataTable DtResultado = new DataTable("Proveedor");
            SqlConnection SqlCon = new SqlConnection(Conexion.Cn);
            try
            {
                SqlCommand SqlCmd = new SqlCommand("spbuscar_proveedor_nombre", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;
                SqlCmd.Parameters.Add("@textobuscar", SqlDbType.NVarChar, 50).Value = textobuscar;

                SqlDataAdapter SqlDat = new SqlDataAdapter(SqlCmd);
                SqlDat.Fill(DtResultado);
            }
            catch { DtResultado = null; }
            return DtResultado;
        }

        public DataTable BuscarRFC(string textobuscar)
        {
            DataTable DtResultado = new DataTable("Proveedor");
            SqlConnection SqlCon = new SqlConnection(Conexion.Cn);
            try
            {
                SqlCommand SqlCmd = new SqlCommand("spbuscar_proveedor_rfc", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;
                SqlCmd.Parameters.Add("@textobuscar", SqlDbType.NVarChar, 50).Value = textobuscar;

                SqlDataAdapter SqlDat = new SqlDataAdapter(SqlCmd);
                SqlDat.Fill(DtResultado);
            }
            catch { DtResultado = null; }
            return DtResultado;
        }
    }
}
