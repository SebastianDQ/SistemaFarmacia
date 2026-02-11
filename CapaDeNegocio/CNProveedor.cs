using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CapaDeDatos;

namespace CapaDeNegocio
{
    public class CNProveedor
    {
        // LISTAR
        public static DataTable Listar()
        {
            CDProveedor Datos = new CDProveedor();
            return Datos.Mostrar();
        }

        // INSERTAR
        public static string Insertar(string nombre, string telefono, string correo, string direccion, string rfc)
        {
            CDProveedor Datos = new CDProveedor();
            Datos.Nombre = nombre;
            Datos.Telefono = telefono;
            Datos.Correo = correo;
            Datos.Direccion = direccion;
            Datos.RFC = rfc;

            return Datos.Insertar(Datos);
        }

        // EDITAR (Nuevo)
        public static string Editar(int id_proveedor, string nombre, string telefono, string correo, string direccion, string rfc)
        {
            CDProveedor Datos = new CDProveedor();
            Datos.IdProveedor = id_proveedor;
            Datos.Nombre = nombre;
            Datos.Telefono = telefono;
            Datos.Correo = correo;
            Datos.Direccion = direccion;
            Datos.RFC = rfc;

            return Datos.Editar(Datos);
        }

        // ELIMINAR (Nuevo)
        public static string Eliminar(int id_proveedor)
        {
            CDProveedor Datos = new CDProveedor();
            Datos.IdProveedor = id_proveedor;

            return Datos.Eliminar(Datos);
        }

        // BUSCAR (Nuevo)
        public static DataTable BuscarNombre(string textobuscar)
        {
            CDProveedor Datos = new CDProveedor();
            return Datos.BuscarNombre(textobuscar);
        }

        public static DataTable BuscarRFC(string textobuscar)
        {
            CDProveedor Datos = new CDProveedor();
            return Datos.BuscarRFC(textobuscar);
        }
    }
}