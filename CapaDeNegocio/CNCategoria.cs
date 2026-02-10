using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CapaDeDatos;

namespace CapaNegocio
{
    public class CNCategoria
    {
        public static DataTable Listar()
        {
            CDCategoria Datos = new CDCategoria();
            return Datos.Listar(); 
        }

        public static string Guardar(string nombre, string descripcion)
        {
            CDCategoria Datos = new CDCategoria();
            Datos.Nombre = nombre;
            Datos.Descripcion = descripcion;
            return Datos.Guardar(Datos);
        }

        public static string Editar(int idcategoria, string nombre, string descripcion)
        {
            CDCategoria Datos = new CDCategoria();
            Datos.Idcategoria = idcategoria;
            Datos.Nombre = nombre;
            Datos.Descripcion = descripcion;
            return Datos.Editar(Datos);
        }

        public static string Eliminar(int idcategoria)
        {
            CDCategoria Datos = new CDCategoria();
            Datos.Idcategoria = idcategoria;
            return Datos.Eliminar(Datos);
        }
    }
}