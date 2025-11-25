using Proyecto2Api.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Proyecto2Api.DAL
{
    public class DalCuatri
    {
        public int CrearCurso(clsCuatrimestres cuatri)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@Nombre", "@Ano", "@Numero", "@FechaInicio", "@FechaFin", "@Activo" };
            return sistema.EXECUTENONQUERY("PA_CrearCuatrimestre", parametros, cuatri.Nombre, cuatri.Ano, cuatri.Numero,
                cuatri.FechaInicio, cuatri.FechaFin, cuatri.Activo);
        }

        public List<clsCuatrimestres> Index(string listar)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@listar" };


            // Ejecuta procedimiento almacenado y obtiene los datos en un DataTable
           DataTable tabla = sistema.GetTable("PA_IndexCuatrimestres", parametros, listar);
           List<clsCuatrimestres> lista = new List<clsCuatrimestres>();

            foreach (DataRow row in tabla.Rows)
            {

                clsCuatrimestres cls = new clsCuatrimestres();
                cls.IdCuatrimestre = Convert.ToInt32(row[0]);
                cls.Nombre = Convert.ToString(row[1]);
                cls.Ano = Convert.ToInt32(row[2]);
                cls.Numero = Convert.ToInt32(row[3]);
                cls.FechaInicio = Convert.ToDateTime(row[4]);
                cls.FechaFin = Convert.ToDateTime(row[5]);
                cls.Activo = Convert.ToBoolean(row[6]);
                lista.Add(cls);
            }
            return lista;
        }

        public class Combo
        {
            public string Value { get; set; }
            public string Text { get; set; }

        }

        public List<Combo> DropDownCuatris()
        {
            DalDatosSistema sistema = new DalDatosSistema();

            string[] Params = { "@operacion" };

            List<Combo> Datos = new List<Combo>();

            DataTable Table = sistema.GetTable("PA_CrearComboCuatris", Params, "CTE");

            foreach (DataRow Row in Table.Rows)
            {
                Combo Model = new Combo();
                Model.Value = Convert.ToString(Row[0]);
                Model.Text = Convert.ToString(Row[1]);
                Datos.Add(Model);
            }
            return Datos;
        }

        public clsCuatrimestres buacarCuatriID(int Id)
        {
            DalDatosSistema sistema = new DalDatosSistema();

            string[] parametros = { "@Id" };

            DataTable table = sistema.GetTable("PA_BuscarCuatriID", parametros, Id);

            clsCuatrimestres cls = new clsCuatrimestres();
            foreach (DataRow row in table.Rows)
            {
                cls.IdCuatrimestre = Convert.ToInt32(row[0]);
                cls.Nombre = Convert.ToString(row[1]);
                cls.Ano = Convert.ToInt32(row[2]);
                cls.Numero = Convert.ToInt32(row[3]);
                cls.FechaInicio = Convert.ToDateTime(row[4]);
                cls.FechaFin = Convert.ToDateTime(row[5]);
                cls.Activo = Convert.ToBoolean(row[6]);
            }
            return cls;
        }
    }
}