using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace CapaDeDatos
{
    public class CDProducto
    {
        public string Nombre { get; set; }
        public string PrincipioActivo { get; set; }
        public string Presentacion { get; set; }
        public string Concentracion { get; set; }
        public bool RequiereReceta { get; set; }
        public decimal Precio { get; set; }
        public int IdCategoria { get; set; }
        public int IdProveedor { get; set; }

        public DataTable Mostrar()
        {
            DataTable DtResultado = new DataTable("Producto");
            SqlConnection SqlCon = new SqlConnection(Conexion.Cn);
            try
            {
                SqlCommand SqlCmd = new SqlCommand("spmostrar_producto", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter SqlDat = new SqlDataAdapter(SqlCmd);
                SqlDat.Fill(DtResultado);
            }
            catch { DtResultado = null; }
            return DtResultado;
        }

        public string Insertar(CDProducto Producto)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection(Conexion.Cn);
            try
            {
                SqlCon.Open();
                SqlCommand SqlCmd = new SqlCommand("spinsertar_producto", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;
                SqlCmd.Parameters.AddWithValue("@nombre", Producto.Nombre);
                SqlCmd.Parameters.AddWithValue("@principio_activo", Producto.PrincipioActivo);
                SqlCmd.Parameters.AddWithValue("@presentacion", Producto.Presentacion);
                SqlCmd.Parameters.AddWithValue("@concentracion", Producto.Concentracion);
                SqlCmd.Parameters.AddWithValue("@requiere_receta", Producto.RequiereReceta);
                SqlCmd.Parameters.AddWithValue("@precio", Producto.Precio);
                SqlCmd.Parameters.AddWithValue("@id_categoria", Producto.IdCategoria);
                SqlCmd.Parameters.AddWithValue("@id_proveedor", Producto.IdProveedor);
                rpta = SqlCmd.ExecuteNonQuery() == 1 ? "OK" : "Error al insertar";
            }
            catch (Exception ex) { rpta = ex.Message; }
            finally { if (SqlCon.State == ConnectionState.Open) SqlCon.Close(); }
            return rpta;
        }
    }
}
