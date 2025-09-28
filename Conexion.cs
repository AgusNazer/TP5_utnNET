using System;
using System.Data;
using System.Data.SqlClient;

namespace TP5_ejercicio1
{
    public class Conexion
    {
        private const string cadenaConexion =
            @"Data Source=localhost\SQLEXPRESS;Initial Catalog=BDSucursales;Integrated Security=True";

        // Método para INSERT, UPDATE, DELETE.
        public int EjecutarOperacion(string consultaSQL, params SqlParameter[] parametros)
        {
            using (SqlConnection sqlConnection = new SqlConnection(cadenaConexion))
            {
                sqlConnection.Open();

                using (SqlCommand sqlCommand = new SqlCommand(consultaSQL, sqlConnection))
                {
                    sqlCommand.Parameters.AddRange(parametros);
                    int filasAfectadas = sqlCommand.ExecuteNonQuery();
                    return filasAfectadas;
                }
            }
        }

        // Método para SELECT.
        public DataTable EjecutarSelect(string consultaSQL, params SqlParameter[] parametros)
        {
            using (SqlConnection sqlConnection = new SqlConnection(cadenaConexion))
            {
                sqlConnection.Open();

                using (SqlCommand sqlCommand = new SqlCommand(consultaSQL, sqlConnection))
                {
                    sqlCommand.Parameters.AddRange(parametros);

                    using (SqlDataAdapter dataAdap = new SqlDataAdapter(sqlCommand))
                    {
                        DataTable dt = new DataTable();
                        dataAdap.Fill(dt);
                        return dt;
                    }
                }
            }
        }
    }
}
