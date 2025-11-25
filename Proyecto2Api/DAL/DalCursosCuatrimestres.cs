using Proyecto2Api.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Proyecto2Api.DAL
{
    public class DalCursosCuatrimestres
    {
        public int CrearCursoCuatri(clsCursosCuatrimestrescs cursoCuatri)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@IdCurso", "@IdCuatrimestre" };
            return sistema.ExecuteScalarInt("PA_CrearCursosCuatrimestre", parametros, cursoCuatri.IdCurso, cursoCuatri.IdCuatrimestre);
        }

        public clsCursosCuatrimestrescs BuscarPorID(int Id)
        {
            DalDatosSistema sistema = new DalDatosSistema();

            string[] parametros = { "@Id" };

            DataTable table = sistema.GetTable("PA_BuscarCuatriCursoID", parametros, Id);

            clsCursosCuatrimestrescs cls = new clsCursosCuatrimestrescs();
            foreach (DataRow row in table.Rows)
            {
                cls.IdCursoCuatrimestre = Convert.ToInt32(row[0]);
                cls.IdCurso = Convert.ToInt32(row[1]);
                cls.IdCuatrimestre = Convert.ToInt32(row[2]);
            }
            return cls;
        }

        public int EliminarPorCurso(int idCurso)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@IdCurso" };
            return sistema.EXECUTENONQUERY("PA_EliminarCursosCuatrimestresPorCurso", parametros, idCurso);
        }

        public List<CuatrimestreCursocs> ObtenerCuatrimestresPorCurso(int idCurso)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@IdCurso" };

            DataTable table = sistema.GetTable("PA_ObtenerCuatrimestresPorCurso", parametros, idCurso);

            List<CuatrimestreCursocs> cuatrimestres = new List<CuatrimestreCursocs>();

            foreach (DataRow row in table.Rows)
            {
                cuatrimestres.Add(new CuatrimestreCursocs
                {
                    IdCuatrimestre = Convert.ToInt32(row["IdCuatrimestre"]),
                    Nombre = Convert.ToString(row["Nombre"]),
                    Ano = Convert.ToInt32(row["Ano"]),
                    Numero = Convert.ToInt32(row["Numero"]),
                    FechaInicio = Convert.ToDateTime(row["FechaInicio"]),
                    FechaFin = Convert.ToDateTime(row["FechaFin"]),
                    Activo = Convert.ToBoolean(row["Activo"])
                });
            }

            return cuatrimestres;
        }

        public clsCurso buacarCursoID(int Id)
        {
            DalDatosSistema sistema = new DalDatosSistema();

            string[] parametros = { "@Id" };

            DataTable table = sistema.GetTable("PA_BuscarCursoID", parametros, Id);

            clsCurso cls = new clsCurso();
            foreach (DataRow row in table.Rows)
            {
                cls.IdCurso = Convert.ToInt32(row[0]);
                cls.Nombre = Convert.ToString(row[1]);
                cls.Descripcion = Convert.ToString(row[2]);
                cls.Activo = Convert.ToBoolean(row[3]);
                cls.Codigo = Convert.ToString(row[4]);

                cls.Creditos = Convert.ToString(row[5]);
            }
            return cls;
        }
    }
}

   

