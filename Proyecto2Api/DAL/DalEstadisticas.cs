using Proyecto2Api.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Proyecto2Api.DAL
{
    // Clase encargada de manejar la obtención de estadísticas de estudiantes por curso y cuatrimestre
    public class DalEstadisticas
    {
        // Método para obtener estadísticas de un curso en un cuatrimestre específico
        public clsEstadisticas ObtenerEstadisticas(int idCuatrimestre, int idCurso)
        {
            // Crear instancia de DalDatosSistema para ejecutar procedimientos almacenados
            DalDatosSistema sistema = new DalDatosSistema();

            // Definir los nombres de los parámetros que se enviarán al procedimiento almacenado
            string[] parametros = { "@IdCuatrimestre", "@IdCurso" };

            // Ejecutar el procedimiento "PA_ObtenerEstadisticas" y obtener los resultados en un DataTable
            DataTable table = sistema.GetTable("PA_ObtenerEstadisticas", parametros, idCuatrimestre, idCurso);

            clsEstadisticas cls = new clsEstadisticas();


            // Verificar si el DataTable tiene filas (si se encontraron estadísticas)
            if (table.Rows.Count > 0)
            {
                // Tomar la primera fila con los resultados
                DataRow row = table.Rows[0];

                // Mapear los valores de la fila a las propiedades del objeto clsEstadisticas
                cls.TotalEstudiantes = Convert.ToInt32(row["TotalEstudiantes"]);
                cls.Evaluados = Convert.ToInt32(row["Evaluados"]);
                cls.PorcentajeParticipacion = Convert.ToDecimal(row["PorcentajeParticipacion"]);
                cls.Aprobados = Convert.ToInt32(row["Aprobados"]);
                cls.Reprobados = Convert.ToInt32(row["Reprobados"]);
                cls.PorcentajeAprobacion = Convert.ToDecimal(row["PorcentajeAprobacion"]);
                cls.PromedioGeneral = Convert.ToDecimal(row["PromedioGeneral"]);
                cls.ParticipacionAlta = Convert.ToInt32(row["ParticipacionAlta"]);
                cls.ParticipacionMedia = Convert.ToInt32(row["ParticipacionMedia"]);
                cls.ParticipacionBaja = Convert.ToInt32(row["ParticipacionBaja"]);
            }

            // Retornar el objeto clsEstadisticas con los datos obtenidos
            return cls;
        }
    }
}
