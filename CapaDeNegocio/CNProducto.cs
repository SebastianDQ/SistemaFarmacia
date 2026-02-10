using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CapaDeDatos;

namespace CapaDeNegocio
{
    public class CNProducto
    {
        public static DataTable Listar()
        {
            CDProducto Datos = new CDProducto();
            return Datos.Mostrar();
        }

        public static string Guardar(string nombre, string principioActivo, string presentacion,
                                    string concentracion, bool requiereReceta, decimal precio,
                                    int idCategoria, int idProveedor)
        {
            CDProducto Datos = new CDProducto();
            Datos.Nombre = nombre;
            Datos.PrincipioActivo = principioActivo;
            Datos.Presentacion = presentacion;
            Datos.Concentracion = concentracion;
            Datos.RequiereReceta = requiereReceta;
            Datos.Precio = precio;
            Datos.IdCategoria = idCategoria;
            Datos.IdProveedor = idProveedor;

            return Datos.Insertar(Datos);
        }
    }
}
