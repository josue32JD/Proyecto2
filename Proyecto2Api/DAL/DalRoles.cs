namespace Proyecto2Api.DAL
{
    using Proyecto2Api.Models;
    using System.Data;

    public class DalRoles
    {
        public int Crear(clsRoles roles)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string []parametros = { "@NombreRol", "@Descripcion", "@Activo", "@FechaCreacion" };
            return sistema.ExecuteScalarInt("PA_CrearRol", parametros, roles.NombreRol, roles.Descripcion, roles.Activo, roles.FechaCreacion);
        }

        public int Editar(clsRoles roles)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@IdRol", "@NombreRol", "@Descripcion", "@Activo", "@FechaCreacion" };
            return sistema.EXECUTENONQUERY("PA_EditarRol", parametros, roles.IdRol, roles.NombreRol, roles.Descripcion, roles.Activo, roles.FechaCreacion);
        }

        public List<clsRoles> Index(string listar)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@listar" };
            DataTable table = sistema.GetTable("PA_IndexRoles", parametros, listar);

            List<clsRoles> lista = new List<clsRoles>();

            foreach (DataRow row in table.Rows)
            {
                clsRoles cls = new clsRoles();
                cls.IdRol = Convert.ToInt32(row[0]);
                cls.NombreRol = Convert.ToString(row[1]);
                cls.Descripcion = Convert.ToString(row[2]);
                cls.Activo = Convert.ToBoolean(row[3]);
                cls.FechaCreacion = Convert.ToDateTime(row[4]);
                lista.Add(cls);
            }
            return lista;
        }

        public clsRoles DetallesRol (int Id)
        {
            DalDatosSistema sistema = new DalDatosSistema();

            string[] parametros = { "@Id" };

            DataTable table = sistema.GetTable("PA_IndexRolID", parametros, Id);

            clsRoles cls = new clsRoles();
            foreach (DataRow row in table.Rows)
            {
                cls.IdRol = Convert.ToInt32(row[0]);
                cls.NombreRol = Convert.ToString(row[1]);
                cls.Descripcion = Convert.ToString(row[2]);
                cls.Activo = Convert.ToBoolean(row[3]);
                cls.FechaCreacion = Convert.ToDateTime(row[4]);
            }
            return cls;
        }

        public int Eliminar(int Id)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@Id" };
            return sistema.EXECUTENONQUERY("PA_EliminarRol", parametros, Id);
        }

        public List<clsRoles> ObtenerRolesPorDocente(int idDocente)
        {
            DalDatosSistema sistema = new DalDatosSistema();

            string[] parametros = { "@IdDocente" };
            DataTable tabla = sistema.GetTable("PA_ObtenerRolesPorDocente", parametros, idDocente);

            List<clsRoles> lista = new List<clsRoles>();

            if (tabla != null && tabla.Rows.Count > 0)
            {
                foreach (DataRow row in tabla.Rows)
                {
                    clsRoles rol = new clsRoles();

                    rol.IdRol = int.Parse(row["IdRol"].ToString());
                    rol.NombreRol = row["NombreRol"].ToString();
                    rol.Descripcion = row["Descripcion"].ToString();
                    rol.Activo = (bool)row["Activo"];
                    rol.FechaCreacion = DateTime.Parse(row["FechaCreacion"].ToString());
                    lista.Add(rol);
                }
            }

            return lista;
        }
    }
}
