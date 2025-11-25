using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Proyecto2Api.Models;

namespace Proyecto2Api.DAL
{
    // Esta clase se encarga de las operaciones de acceso a datos para docentes, 
    // incluyendo creación de docentes, validación de usuario y correo, 
    // obtención de información de un docente específico y listado de todos los docentes.
    public class DalDocentes
    {
        // Método para crear un nuevo docente en la base de datos
        public int CrearDocente(clsDocente models)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            // Definir parámetros del procedimiento almacenado
            string[] parametros = { "@Usuario", "@Nombre", "@Apellidos", "@Email", "@Activo", "@password" };

            // Ejecutar procedimiento almacenado y devolver el resultado
            return sistema.EXECUTENONQUERY("PA_CrearDocente", parametros, models.Usuario, models.Nombre, models.Apellidos, models.Email,
                models.Activo, models.password);
        }

        public int validarUsuario(string Usuario)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@Usuario" };
            return sistema.Validar("PA_UsuarioRepetido", parametros, Usuario);
        }

        public int validarCorreo(string Correo)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@Email" };
            return sistema.Validar("PA_ValidarCorreoRepetido", parametros, Correo);
        }

        // Método para obtener los datos completos de un docente por su usuario
        public clsDocente datosDocenteUsuario(string Usuario)
        {
            DalDatosSistema sistema = new DalDatosSistema();

            string[] parametros = { "@Usuario" };

            DataTable table = sistema.GetTable("PA_BuscarDocentePorUsuario", parametros, Usuario);

            clsDocente cls = new clsDocente();
            foreach (DataRow row in table.Rows)
            {
                cls.IdDocente = Convert.ToInt32(row[0]);
                cls.Usuario = Convert.ToString(row[1]);
                cls.Nombre = Convert.ToString(row[2]);
                cls.Apellidos = Convert.ToString(row[3]);
                cls.Email = Convert.ToString(row[4]);
                cls.Activo = Convert.ToBoolean(row[5]);
                cls.password = Convert.ToString(row[6]);
            }
            return cls;
        }

        // Método para listar todos los docentes según el parámetro 'listar'
        public List<clsDocente> IndexDocentes (string listar)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@listar" };

            // Ejecuta procedimiento almacenado y obtiene los datos en un DataTable
            DataTable tabla = sistema.GetTable("PA_IndexDocentes", parametros, listar);

            List<clsDocente> clsl = new List<clsDocente>();

            // Mapear cada fila del DataTable a un objeto clsDocente
            foreach (DataRow row in tabla.Rows)
            {
                clsDocente cls = new clsDocente();
                cls.IdDocente = Convert.ToInt32(row[0]);
                cls.Usuario = Convert.ToString(row[1]);
                cls.Nombre = Convert.ToString(row[2]);
                cls.Apellidos = Convert.ToString(row[3]);
                cls.Email = Convert.ToString(row[4]);
                cls.Activo = Convert.ToBoolean(row[5]);
                cls.password = Convert.ToString(row[6]);
                clsl.Add(cls);
            }
            return clsl;
        }
    }
}
