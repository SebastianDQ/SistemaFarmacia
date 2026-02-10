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
        public static DataTable Listar()
        {
            CDProveedor Datos = new CDProveedor();
            return Datos.Mostrar();
        }
        public static string Guardar(string nombre, string telefono, string correo, string direccion, string rfc)
        {
            CDProveedor Datos = new CDProveedor();
            Datos.Nombre = nombre;
            Datos.Telefono = telefono;
            Datos.Correo = correo;
            Datos.Direccion = direccion;
            Datos.RFC = rfc;
            return Datos.Insertar(Datos);
        }
    }
}