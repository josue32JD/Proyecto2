using Proyecto2Api.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Proyecto2Api.DAL
{
    public class DalCursos
    {

        public int EditarCurso (clsCurso curso)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@IdCurso", "@Nombre", "@Descripcion", "@Activo", "@Codigo", "@Creditos" };
            return sistema.ExecuteScalarInt("PA_EditarCurso", parametros, curso.IdCurso, curso.Nombre, curso.Descripcion,
                curso.Activo, curso.Codigo, curso.Creditos);
        }

        public int EliminarCurso(int idCurso)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@IdCurso" };
            return sistema.ExecuteScalarInt("PA_EliminarCurso", parametros, idCurso);
        }

        public List<clsCurso> IndexCurso(string listar)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@listar" };
            DataTable table = sistema.GetTable("PA_IndexCursos", parametros, listar);

            List<clsCurso> lista = new List<clsCurso>();

            foreach(DataRow row in table.Rows)
            {
                clsCurso cls = new clsCurso();
                cls.IdCurso = Convert.ToInt32(row[0]);
                cls.Nombre = Convert.ToString(row[1]);
                cls.Descripcion = Convert.ToString(row[2]);
                cls.Activo = Convert.ToBoolean(row[3]);
                cls.Codigo = Convert.ToString(row[4]);
               
                cls.Creditos = Convert.ToString(row[5]);
                lista.Add(cls);
            }
            return lista;
        }

        public class Combo
        {
            public string Value { get; set; }
            public string Text { get; set; }

        }

        public List<Combo> DropDownCursos()
        {
            DalDatosSistema sistema = new DalDatosSistema();

            string[] Params = { "@operacion" };

            List<Combo> Datos = new List<Combo>();

            DataTable Table = sistema.GetTable("PA_CrearComboCursos", Params, "CTE");

            foreach (DataRow Row in Table.Rows)
            {
                Combo Model = new Combo();
                Model.Value = Convert.ToString(Row[0]);
                Model.Text = Convert.ToString(Row[1]);
                Datos.Add(Model);
            }
            return Datos;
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

        // Crear curso y devolver el ID generado
        public int CrearCursoYObtenerID(clsCurso curso)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@Nombre", "@Descripcion", "@Activo", "@Codigo", "@Creditos" };

            // Usar ExecuteScalarInt para obtener el ID
            return sistema.ExecuteScalarInt("PA_CrearCurso2", parametros,
                curso.Nombre, curso.Descripcion, curso.Activo, curso.Codigo, curso.Creditos);
        }
    }
}