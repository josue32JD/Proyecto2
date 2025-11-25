using Proyecto2Api.Models;
using System.Data;

namespace Proyecto2Api.DAL
{
    public class DalUsuarioRoles
    {
        // Asignar un rol a un docente
        public int CrearAsignarRol(int idDocente, int idRol, int asignadoPor)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@IdDocente", "@IdRol", "@AsignadoPor" };
            return sistema.ExecuteScalarInt("PA_CrearAsignarRolDocente", parametros, idDocente, idRol, asignadoPor);
        }

        // Quitar un rol a un docente (desactivar)
        public int EditQuitarRol(int idUsuarioRol, int modificadoPor)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@IdUsuarioRol", "@ModificadoPor" };
            return sistema.EXECUTENONQUERY("PA_EditQuitarRolDocente", parametros, idUsuarioRol, modificadoPor);
        }

        // Listar todos los docentes con sus roles
        public List<clsDocenteConRoles> Index(string listar)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@listar" };
            DataTable tabla = sistema.GetTable("PA_IndexDocentesConRoles", parametros, listar);

            List<clsDocenteConRoles> lista = new List<clsDocenteConRoles>();

            foreach (DataRow row in tabla.Rows)
            {
                clsDocenteConRoles item = new clsDocenteConRoles
                {
                    IdDocente = Convert.ToInt32(row["IdDocente"]),
                    Usuario = Convert.ToString(row["Usuario"]),
                    Nombre = Convert.ToString(row["Nombre"]),
                    Apellidos = Convert.ToString(row["Apellidos"]),
                    NombreCompleto = Convert.ToString(row["NombreCompleto"]),
                    Email = Convert.ToString(row["Email"]),
                    DocenteActivo = Convert.ToBoolean(row["DocenteActivo"]),
                    RolesAsignados = row["RolesAsignados"] != DBNull.Value ? Convert.ToString(row["RolesAsignados"]) : ""
                };

                // Convertir string de roles separados por coma en lista
                if (!string.IsNullOrEmpty(item.RolesAsignados))
                {
                    item.ListaRoles = new List<string>(item.RolesAsignados.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries));
                }
                else
                {
                    item.ListaRoles = new List<string>();
                }

                lista.Add(item);
            }
            
            return lista;
        }

        public List<clsUsuarioRol> ObtenerRolesDocenteID(int idDocente)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = { "@IdDocente" };

            DataTable table = sistema.GetTable("PA_ObtenerRolesDocenteID", parametros, idDocente);

            List<clsUsuarioRol> roles = new List<clsUsuarioRol>();

            foreach (DataRow row in table.Rows)
            {
                roles.Add(new clsUsuarioRol
                {
                    IdUsuarioRol = Convert.ToInt32(row["IdUsuarioRol"]),
                    IdDocente = Convert.ToInt32(row["IdDocente"]),
                    IdRol = Convert.ToInt32(row["IdRol"]),
                    NombreRol = Convert.ToString(row["NombreRol"]),
                    DescripcionRol = Convert.ToString(row["DescripcionRol"]),
                    FechaAsignacion = Convert.ToDateTime(row["FechaAsignacion"]),
                    AsignadoPor = Convert.ToInt32(row["AsignadoPor"]),
                    AsignadoPorNombre = Convert.ToString(row["AsignadoPorNombre"]),
                    Activo = Convert.ToBoolean(row["Activo"])
                });
            }

            return roles;
        }
    }
}





