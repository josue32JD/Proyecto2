using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Proyecto2Api.DAL;
using Proyecto2Api.Models;

namespace Proyecto_1.DAL
{
    public class DalMatricula
    {
        public int CrearMatricula(clsMatricula matricula)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@IdEstudiante", "@IdCursoCuatrimestre", "@FechaMatricula" };
            return sistema.EXECUTENONQUERY("PA_CrearMatricula", parametros, matricula.IdEstudiante, 
                matricula.IdCursoCuatrimestre, matricula.FechaMatricula);
        }
    }
}
