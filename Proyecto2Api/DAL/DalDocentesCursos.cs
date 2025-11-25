namespace Proyecto2Api.DAL
{
    using Proyecto2Api.Models;
    using System.Data;

    public class DalDocentesCursos
    {
        // Listar todas las asignaciones
        public List<clsDocenteCurso> ListarAsignaciones()
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { };
            DataTable tabla = sistema.GetTable("PA_ListarDocentesCursos", parametros);

            List<clsDocenteCurso> lista = new List<clsDocenteCurso>();

            foreach (DataRow row in tabla.Rows)
            {
                lista.Add(new clsDocenteCurso
                {
                    IdDocenteCurso = Convert.ToInt32(row["IdDocenteCurso"]),
                    IdDocente = Convert.ToInt32(row["IdDocente"]),
                    NombreDocente = Convert.ToString(row["NombreDocente"]),
                    EmailDocente = Convert.ToString(row["EmailDocente"]),
                    IdCurso = Convert.ToInt32(row["IdCurso"]),
                    NombreCurso = Convert.ToString(row["NombreCurso"]),
                    CodigoCurso = Convert.ToString(row["CodigoCurso"]),
                    IdCuatrimestre = Convert.ToInt32(row["IdCuatrimestre"]),
                    NombreCuatrimestre = Convert.ToString(row["NombreCuatrimestre"]),
                    Horario = row["Horario"] != DBNull.Value ? Convert.ToString(row["Horario"]) : "",
                    FechaAsignacion = Convert.ToDateTime(row["FechaAsignacion"]),
                    Activo = Convert.ToBoolean(row["Activo"])
                });
            }

            return lista;
        }

        // Asignar docente a curso
        public int AsignarDocente(int idDocente, int idCursoCuatrimestre, string horario, int asignadoPor)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@IdDocente", "@IdCursoCuatrimestre", "@Horario", "@AsignadoPor" };
            return sistema.EXECUTENONQUERY("PA_AsignarDocenteCurso", parametros,
                idDocente, idCursoCuatrimestre, horario, asignadoPor);
        }

        // Obtener asignaciones de un docente
        public List<clsDocenteCurso> ObtenerAsignacionesDocente(int idDocente)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@IdDocente" };
            DataTable tabla = sistema.GetTable("PA_ObtenerAsignacionesDocente", parametros, idDocente);

            List<clsDocenteCurso> lista = new List<clsDocenteCurso>();

            foreach (DataRow row in tabla.Rows)
            {
                lista.Add(new clsDocenteCurso
                {
                    IdDocenteCurso = Convert.ToInt32(row["IdDocenteCurso"]),
                    NombreCurso = Convert.ToString(row["NombreCurso"]),
                    CodigoCurso = Convert.ToString(row["CodigoCurso"]),
                    NombreCuatrimestre = Convert.ToString(row["NombreCuatrimestre"]),
                    Horario = row["Horario"] != DBNull.Value ? Convert.ToString(row["Horario"]) : "",
                    FechaAsignacion = Convert.ToDateTime(row["FechaAsignacion"])
                });
            }

            return lista;
        }

        // Quitar docente de curso
        public int QuitarDocente(int idDocenteCurso)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@IdDocenteCurso" };
            return sistema.EXECUTENONQUERY("PA_QuitarDocenteCurso", parametros, idDocenteCurso);
        }

        // Obtener cursos disponibles por cuatrimestre
        public List<clsCursoCuatrimestre> ObtenerCursosPorCuatrimestre(int idCuatrimestre)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@IdCuatrimestre" };
            DataTable tabla = sistema.GetTable("PA_ObtenerCursosPorCuatrimestre", parametros, idCuatrimestre);

            List<clsCursoCuatrimestre> lista = new List<clsCursoCuatrimestre>();

            foreach (DataRow row in tabla.Rows)
            {
                lista.Add(new clsCursoCuatrimestre
                {
                    IdCursoCuatrimestre = Convert.ToInt32(row["IdCursoCuatrimestre"]),
                    IdCurso = Convert.ToInt32(row["IdCurso"]),
                    NombreCurso = Convert.ToString(row["NombreCurso"]),
                    CodigoCurso = Convert.ToString(row["CodigoCurso"]),
                    Creditos = Convert.ToString(row["Creditos"])
                });
            }

            return lista;
        }
    }
}
