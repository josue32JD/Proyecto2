using Proyecto2Api.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Proyecto2Api.DAL
{
    // Clase encargada de manejar operaciones relacionadas con los estudiantes en la base de datos
    public class DalEstudientes
    {
        public int CrearEstudiante(clsEstudientes models)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@Identificacion", "@Nombre", "@Apellidos", "@FechaNacimiento", "@Provincia", "@Canton", "@Distrito",
                "@Email", "@Activo" };
            return sistema.ExecuteScalarInt("PA_CrearEstudiante", parametros, models.Identificacion, models.Nombre, models.Apellidos,
                models.FechaNacimiento,models.Provincia, models.Canton, models.Distrito, models.Email, models.Activo);
        }

        public int ValidarCorreoDuplicado(string Correo)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@Email" };
            return sistema.Validar("PA_CorreoRepetidoEstudiante", parametros, Correo);
        }

        public int ValidarIdentificacionDuplicada(string identificacion)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@Id" };
            return sistema.Validar("PA_IdentificacionRepetidaEstudiante", parametros, identificacion);
        }

        public List<clsEstudientes> IndexEstudiantes(string listar)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@listar" };

            DataTable tabla = sistema.GetTable("PA_IndexEstudiantes", parametros, listar);

            List<clsEstudientes> clsl = new List<clsEstudientes>();
            foreach (DataRow row in tabla.Rows)
            {
                clsEstudientes cls = new clsEstudientes();
                cls.IdEstudiante= Convert.ToInt32(row[0]);
                cls.Identificacion = Convert.ToString(row[1]);
                cls.Nombre = Convert.ToString(row[2]);
                cls.Apellidos = Convert.ToString(row[3]);
                cls.FechaNacimiento = Convert.ToDateTime(row[4]);
                cls.Provincia = Convert.ToString(row[5]);
                cls.Canton = Convert.ToString(row[6]);
                cls.Distrito = Convert.ToString(row[7]);
                cls.Email = Convert.ToString(row[8]);
                cls.Activo = Convert.ToBoolean(row[9]);
                clsl.Add(cls);
            }
            return clsl;
        }

        public clsEstudientes BuscarPorIDENT(string Id)
        {
            DalDatosSistema sistema = new DalDatosSistema();

            string[] parametros = { "@Id" };

            DataTable table = sistema.GetTable("PA_BuscarIdentificacionEstudiante", parametros, Id);

            clsEstudientes cls = new clsEstudientes();
            foreach (DataRow row in table.Rows)
            {
                cls.IdEstudiante = Convert.ToInt32(row[0]);
                cls.Identificacion = Convert.ToString(row[1]);
                cls.Nombre = Convert.ToString(row[2]);
                cls.Apellidos = Convert.ToString(row[3]);
                cls.FechaNacimiento = Convert.ToDateTime(row[4]);
                cls.Provincia = Convert.ToString(row[5]);
                cls.Canton = Convert.ToString(row[6]);
                cls.Distrito = Convert.ToString(row[7]);
                cls.Email = Convert.ToString(row[8]);
                cls.Activo = Convert.ToBoolean(row[9]);
            }
            return cls;
        }

        public clsEstudientes BuscarPorID(int Id)
        {
            DalDatosSistema sistema = new DalDatosSistema();

            string[] parametros = { "@Id" };

            DataTable table = sistema.GetTable("PA_BuscarEstudianteId", parametros, Id);

            clsEstudientes cls = new clsEstudientes();
            foreach (DataRow row in table.Rows)
            {
                cls.IdEstudiante = Convert.ToInt32(row[0]);
                cls.Identificacion = Convert.ToString(row[1]);
                cls.Nombre = Convert.ToString(row[2]);
                cls.Apellidos = Convert.ToString(row[3]);
                cls.FechaNacimiento = Convert.ToDateTime(row[4]);
                cls.Provincia = Convert.ToString(row[5]);
                cls.Canton = Convert.ToString(row[6]);
                cls.Distrito = Convert.ToString(row[7]);
                cls.Email = Convert.ToString(row[8]);
                cls.Activo = Convert.ToBoolean(row[9]);
            }
            return cls;
        }

        public List<clsCursoMatriculadoV> ObtenerCursosEstudiante(int idEstudiante)
        {
            List<clsCursoMatriculadoV> cursos = new List<clsCursoMatriculadoV>();
            DalDatosSistema sistema = new DalDatosSistema();

            string[] parametros = { "@IdEstudiante" };
            DataTable tabla = sistema.GetTable("PA_ObtenerCursosEstudiante", parametros, idEstudiante);

            foreach (DataRow row in tabla.Rows)
            {
                cursos.Add(new clsCursoMatriculadoV
                {
                    IdMatricula = Convert.ToInt32(row["IdMatricula"]),
                    NombreCurso = row["NombreCurso"].ToString(),
                    NombreCuatrimestre = row["NombreCuatrimestre"].ToString(),
                    FechaMatricula = Convert.ToDateTime(row["FechaMatricula"]),

                    Nota = row["Nota"] != DBNull.Value ? Convert.ToDecimal(row["Nota"]) : (decimal?)null,
                    Estado = row["Estado"] != DBNull.Value ? Convert.ToString(row["Estado"]) : null,
                    IdEvaluacion = row["IdEvaluacion"] != DBNull.Value ? Convert.ToInt32(row["IdEvaluacion"]) : (int?)null
                });
            }
            return cursos;
        }

        // Método para buscar estudiantes por nombre, apellidos, identificación o email
        public List<clsEstudientes> BuscadorEstudiantes(string dato)
        {
            List<clsEstudientes> lista = new List<clsEstudientes>();
            DalDatosSistema sistema = new DalDatosSistema();

            string[] parametros = { "@Dato" };

            // Ejecutar el procedimiento almacenado "PA_Buscardor" pasando el dato de búsqueda
            // Si 'dato' es null, se envía un string vacío para evitar errores
            DataTable tabla = sistema.GetTable("PA_Buscardor", parametros, dato ?? "");

            foreach (DataRow row in tabla.Rows)
            {
                lista.Add(new clsEstudientes
                {
                    // Crear un objeto clsEstudientes con la información de la fila y agregarlo a la lista
                    IdEstudiante = Convert.ToInt32(row["IdEstudiante"]),
                    Identificacion = row["Identificacion"].ToString(),
                    Nombre = row["Nombre"].ToString(),
                    Apellidos = row["Apellidos"].ToString(),
                    Email = row["Email"].ToString()
                });
            }

            return lista;
        }
    }
}