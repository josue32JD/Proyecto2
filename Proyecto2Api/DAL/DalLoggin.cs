using Proyecto2Api.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Proyecto2Api.DAL
{
    // Clase encargada de manejar la validación de credenciales de los docentes
    public class DalLoggin
    {
        public clsDocente ValidarCredenciales(string usuario, string contrasena)
        {
            // Método que valida las credenciales de un usuario (docente)

            // Inicializar la variable que contendrá el docente si las credenciales son correctas
            clsDocente docente = null;
            DalDatosSistema sistema = new DalDatosSistema();

            // Definir los nombres de los parámetros que se enviarán al procedimiento almacenado
            string[] parametros = { "@password" , "@Usuario", };

            // Ejecutar el procedimiento almacenado "PA_ValidarContrasena" pasando la contraseña y usuario
            DataTable tabla = sistema.GetTable("PA_ValidarContrasena", parametros, contrasena, usuario);

            // Verificar si la tabla devuelta tiene datos
            if (tabla != null && tabla.Rows.Count > 0)
            {
                // Tomar la primera fila del resultado
                DataRow row = tabla.Rows[0];

                // Verificar si el resultado es exitoso
                if (row["Resultado"] != DBNull.Value && Convert.ToInt32(row["Resultado"]) == 1)
                {
                    // Crear un objeto clsDocente con los datos del docente recuperados de la base de datos
                    docente = new clsDocente
                    {
                        IdDocente = Convert.ToInt32(row["IdDocente"]),
                        Usuario = row["Usuario"].ToString(),
                        Nombre = row["Nombre"].ToString(),
                        Apellidos = row["Apellidos"].ToString(),
                        Email = row["Email"].ToString()
                    };
                }
            }

            // Retornar el docente si se validaron las credenciales correctamente, o null si no
            return docente; 
        }
    }
}

