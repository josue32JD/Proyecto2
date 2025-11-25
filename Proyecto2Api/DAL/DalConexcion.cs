using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Proyecto2Api.DAL
{
    // Clase encargada de manejar la conexión a la base de datos
    public class DalConexcion
    {
        // Cadena de conexión a SQL Server
        //public string SQLCONNECTION = "Data Source = JOSUE32; Initial Catalog = Proyecto_1; Integrated Security = True";

        // Objeto SqlConnection para manejar la conexión
        private readonly string SQLCONNECTION;
        public SqlConnection conexion { get; set; }

        public DalConexcion () 
        {
            var configuracion = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json").Build();

            SQLCONNECTION = configuracion.GetConnectionString("ConexionBaseDatos");
        }

        // Método para abrir la conexión a la base de datos
        public SqlConnection AbrirConexion()
        {
            try
            {
                // Inicializa la conexión con la cadena de conexión
                conexion = new SqlConnection(SQLCONNECTION);
                // Abre la conexión
                this.conexion.Open();
                // Retorna la conexión abierta
                return conexion;
            }
            catch (Exception e) { }

            // Retorna la conexión
            return conexion;
        }

        // Método para cerrar la conexión de manera segura
        public void CerrarConexion()
        {
            if (conexion != null)
            {
                conexion.Close();
            }
        }

        // Método alternativo para cerrar la conexión
        public void Cerrar()
        {
            this.conexion.Close();
        }
    }
}
