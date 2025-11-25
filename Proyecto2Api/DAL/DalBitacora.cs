namespace Proyecto2Api.DAL
{
    using Proyecto2Api.Models;
    using System.Data;

    public class DalBitacora
    {
        public int Crear (clsBitacora bitacora)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            string[] parametros = {"@IdDocente","@Usuario", "@Accion","@Modulo","@FechaHora",  "@DireccionIP" };
            return sistema.EXECUTENONQUERY("PA_CrearBitacora", parametros, bitacora.IdDocente ?? (object)DBNull.Value, bitacora.Usuario, 
                bitacora.Accion, bitacora.Modulo, bitacora.FechaHora , bitacora.DireccionIP ?? (object)DBNull.Value);
        }

        // Obtener registros con filtros
        public List<clsBitacora> ObtenerRegistros(string usuario = null, string modulo = null, DateTime? fechaInicio = null, DateTime? fechaFin = null)
        {
            DalDatosSistema sistema = new DalDatosSistema();
            List<clsBitacora> lista = new List<clsBitacora>();

            string[] parametros = {"@Usuario","@Modulo", "@FechaInicio","@FechaFin"};

            // Obtener DataTable
            DataTable tabla = sistema.GetTable("PA_ObtenerBitacora", parametros, usuario ?? (object)DBNull.Value, modulo ?? (object)DBNull.Value,fechaInicio ?? (object)DBNull.Value,fechaFin ?? (object)DBNull.Value);

            // Convertir DataTable a List
            foreach (DataRow row in tabla.Rows)
            {
                lista.Add(new clsBitacora
                {
                    IdBitacora = Convert.ToInt32(row["IdBitacora"]),
                    IdDocente = row["IdDocente"] == DBNull.Value ? null : (int?)Convert.ToInt32(row["IdDocente"]),
                    Usuario = row["Usuario"].ToString(),
                    Accion = row["Accion"].ToString(),
                    Modulo = row["Modulo"].ToString(),
                    FechaHora = Convert.ToDateTime(row["FechaHora"]),
                    DireccionIP = row["DireccionIP"] == DBNull.Value ? null : row["DireccionIP"].ToString()
                });
            }

            return lista;
        }
    }
}

