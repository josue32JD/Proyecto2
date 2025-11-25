using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;

namespace Proyecto2Api.DAL
{
    // Clase para ejecutar procedimientos almacenados y obtener resultados
    public class DalDatosSistema
    {
        // Ejecuta un procedimiento almacenado que no devuelve datos.
        public int EXECUTENONQUERY(string nomProcedimiento, string[] nomParametro, params object[] valParametros)
        {
            SqlCommand sqlCom = new SqlCommand();
            DalConexcion conexion = new DalConexcion();

            sqlCom.Connection = conexion.AbrirConexion();
            sqlCom.CommandText = nomProcedimiento;
            sqlCom.CommandType = CommandType.StoredProcedure;

            int result = 0;

            // Verifica que los parámetros coincidan
            if (nomProcedimiento.Length != 0 && nomParametro.Length == valParametros.Length)
            {
                int contador = 0;

                // Agrega los parámetros al comando
                foreach (string parametros in nomParametro)
                {
                    sqlCom.Parameters.AddWithValue(parametros, valParametros[contador++]);
                }
                    
                try
                {
                    if (sqlCom.Connection.State == ConnectionState.Closed)
                    {
                        sqlCom.Connection.Open();
                    }
                    result = sqlCom.ExecuteNonQuery();
                    // Ajusta el valor de retorno según el resultado
                    if (result == -1)
                    {
                        result = 1;
                    }
                    else
                    {
                        result = 0;
                    }
                }
                catch (Exception e) 
                {
                
                }

            }
            return result;
        }

        // Ejecuta un procedimiento almacenado y devuelve un DataTable con los resultados
        public DataTable GetTable(string nomProcedimiento, string[] nomParametros, params Object[] valParametros)
        {
            DataTable dataTable = new DataTable();
            DalConexcion conexion = new DalConexcion();
            SqlCommand commandSql = new SqlCommand();

            commandSql.Connection = conexion.AbrirConexion();
            commandSql.CommandText = nomProcedimiento;
            commandSql.CommandType = CommandType.StoredProcedure;

            // Verifica que los parámetros coincidan
            if (nomProcedimiento.Length != 0 && nomParametros.Length == valParametros.Length)
            {
                int i = 0;
                foreach (string parametros in nomParametros)
                    commandSql.Parameters.AddWithValue(parametros, valParametros[i++]);
                try
                {
                    SqlDataReader dr = commandSql.ExecuteReader();
                    dataTable.Load(dr);
                    conexion.CerrarConexion();
                    return dataTable;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                }
            }
            return dataTable;
        }

        // Ejecuta un procedimiento almacenado y devuelve un entero (ExecuteScalar)
        public int ExecuteScalarInt(string nomProcedimiento, string[] nomParametros, params object[] valParametros)
        {
            DalConexcion conexion = new DalConexcion();
            SqlCommand cmd = new SqlCommand(nomProcedimiento, conexion.AbrirConexion())
            {
                CommandType = CommandType.StoredProcedure
            };

            // Agrega parámetros al comando
            for (int i = 0; i < nomParametros.Length; i++)
                cmd.Parameters.AddWithValue(nomParametros[i], valParametros[i]);

            try
            {
                if (cmd.Connection.State == ConnectionState.Closed)
                    cmd.Connection.Open();

                object result = cmd.ExecuteScalar();
                return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
            }
        }

        // Método para validar un procedimiento que devuelve un valor escalar
        public int Validar(string nomprocedimiento, string[] nomparametros, params object[] valparametros)
        {
            DalConexcion conexion = new DalConexcion();
            SqlCommand cmd = new SqlCommand();

            cmd.Connection = conexion.AbrirConexion();
            cmd.CommandText = nomprocedimiento;
            cmd.CommandType = CommandType.StoredProcedure;

            // Agregar parámetros al comando
            for (int i = 0; i < nomparametros.Length; i++)
            {
                cmd.Parameters.AddWithValue(nomparametros[i], valparametros[i]);
            }

            try
            {
                // Verificar estado de la conexión
                if (cmd.Connection.State == ConnectionState.Closed)
                {
                    cmd.Connection.Open();
                }

                // Obtener el valor de retorno del procedimiento almacenado
                object result = cmd.ExecuteScalar();

                // Imprimir el resultado para depuración
                Console.WriteLine($"Resultado del procedimiento: {result}");

                // Verificar si el resultado es null antes de convertirlo
                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToInt32(result);
                }
                else
                {
                    return 0; 
                }
            }
            catch (Exception ex)
            {
               
                Console.WriteLine($"Error al ejecutar el procedimiento almacenado: {ex.Message}");
                return 0; 
            }
            finally
            {
                // Asegúrate de cerrar la conexión si está abierta
                if (cmd.Connection.State == ConnectionState.Open)
                {
                    cmd.Connection.Close();
                }
            }
        }

    }
}
