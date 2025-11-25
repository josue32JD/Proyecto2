using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Proyecto2Api.Models;

namespace Proyecto2Api.DAL
{
    public class DalEvaluaciones
    {
        public int CrearEvaluacion (clsEvaluaciones evaluaciones)
        {
            //Se puede cambiar de metodo ;)
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@IdMatricula", "@Nota", "@TipoParticipacion", 
                "@Observaciones", "@Estado", "@FechaEvaluacion","@FechaModificacion"};
            return sistema.ExecuteScalarInt("Pa_CrearEvaluacion", parametros, evaluaciones.IdMatricula,
                evaluaciones.Nota, evaluaciones.TipoParticipacion, evaluaciones.Observaciones, evaluaciones.Estado,
                evaluaciones.FechaEvaluacion, evaluaciones.FechaModificacion);
        }

        public clsEvaluaciones buacarEvaluacionID(int Id)
        {
            DalDatosSistema sistema = new DalDatosSistema();

            string[] parametros = { "@Id" };

            DataTable table = sistema.GetTable("PA_BuscarPorIDEvaluaciones", parametros, Id);

            clsEvaluaciones cls = new clsEvaluaciones();
            foreach (DataRow row in table.Rows)
            {
                cls.IdEvaluacion = Convert.ToInt32(row[0]);
                cls.Nota = Convert.ToDecimal(row[1]);
                cls.TipoParticipacion = Convert.ToString(row[2]);
                cls.Observaciones = Convert.ToString(row[3]);
                cls.Estado = Convert.ToString(row[4]);
                cls.FechaEvaluacion = Convert.ToDateTime(row[5]);
                cls.FechaModificacion = row[6] != DBNull.Value ? Convert.ToDateTime(row[6]) : (DateTime?)null;
                cls.IdMatricula = Convert.ToInt32(row[7]);
                cls.IdEstudiante = Convert.ToInt32(row[8]); 
            }
            return cls;
        }

        public clsMatricula buscarMatriculaDEstudiante (int idMatricula, int idestudiante)
        {
            DalDatosSistema sistema = new DalDatosSistema();

            string[] parametros = { "@Id", "@IdEstudiante" };

            DataTable table = sistema.GetTable("PA_BuscarMatriculaIdEstudiante", parametros, idMatricula, idestudiante);

            clsMatricula cls = new clsMatricula();
            foreach (DataRow row in table.Rows)
            {
                cls.IdMatricula = Convert.ToInt32(row[0]);
                cls.IdEstudiante = Convert.ToInt32(row[1]);
                cls.IdCursoCuatrimestre = Convert.ToInt32(row[2]);
                cls.FechaMatricula = Convert.ToDateTime(row[3]);

            }
            return cls;
        }

        public bool ExisteEvaluacion(int idMatricula)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@IdMatricula" };

            DataTable tabla = sistema.GetTable("PA_ValidarMatricula", parametros, idMatricula);

            if (tabla != null && tabla.Rows.Count > 0)
            {
                return Convert.ToInt32(tabla.Rows[0][0]) > 0;
            }

            return false;
        }

        //Metodo para editar la evaluación
        public int EditarEvaluacion(clsEvaluaciones editar)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] param = { "@IdEvaluacion", "@IdMatricula", "@Nota", "@TipoParticipacion", "@Observaciones", "@Estado", "@FechaEvaluacion", "@FechaModificacion" };
            return sistema.EXECUTENONQUERY("PA_EditarEvaluacion", param, editar.IdEvaluacion,editar.IdMatricula,
               editar.Nota, editar.TipoParticipacion, editar.Observaciones, editar.Estado,editar.FechaEvaluacion
              , editar.FechaModificacion);
        }

        // Obtener historial completo de un estudiante
        public List<clsHistorialCurso> ObtenerHistorialEstudiante(int idEstudiante)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@IdEstudiante" };
            DataTable tabla = sistema.GetTable("PA_ObtenerHistorialEstudiante", parametros, idEstudiante);

            List<clsHistorialCurso> lista = new List<clsHistorialCurso>();

            foreach (DataRow row in tabla.Rows)
            {
                lista.Add(new clsHistorialCurso
                {
                    IdEvaluacion = row["IdEvaluacion"] != DBNull.Value ? Convert.ToInt32(row["IdEvaluacion"]) : 0,
                    IdMatricula = Convert.ToInt32(row["IdMatricula"]),
                    Nota = row["Nota"] != DBNull.Value ? Convert.ToDecimal(row["Nota"]) : 0,
                    TipoParticipacion = row["TipoParticipacion"] != DBNull.Value ? Convert.ToString(row["TipoParticipacion"]) : "",
                    Estado = row["Estado"] != DBNull.Value ? Convert.ToString(row["Estado"]) : "",
                    FechaEvaluacion = row["FechaEvaluacion"] != DBNull.Value ? Convert.ToDateTime(row["FechaEvaluacion"]) : (DateTime?)null,
                    NombreCurso = Convert.ToString(row["NombreCurso"]),
                    CodigoCurso = row["CodigoCurso"] != DBNull.Value ? Convert.ToString(row["CodigoCurso"]) : "",
                    CuatrimestreCompleto = Convert.ToString(row["CuatrimestreCompleto"]),
                    Ano = Convert.ToInt32(row["Ano"]),
                    Numero = Convert.ToInt32(row["Numero"])
                });
            }

            return lista;
        }
    }
}

