using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace TP5_ejercicio1
{
    public class Negocio
    {
        private static string consultaSQL;
        private static Conexion conexion = new Conexion();

        public static DataTable ObtenerTodasSucursales()
        {
            consultaSQL = @"SELECT s.Id_Sucursal, s.NombreSucursal AS Nombre, s.DescripcionSucursal AS Descripcion, s.DireccionSucursal AS Direccion, p.DescripcionProvincia AS Provincia
                            FROM Sucursal s
                            INNER JOIN Provincia p ON s.Id_ProvinciaSucursal = p.Id_Provincia";

            DataTable dataTable = conexion.EjecutarSelect(consultaSQL);

            return dataTable;
        }

        public static DataTable ObtenerSucursalesFiltradas(Filtros filtros)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();

            consultaSQL = @"SELECT s.Id_Sucursal, s.NombreSucursal AS Nombre, s.DescripcionSucursal AS Descripcion, s.DireccionSucursal AS Direccion, p.DescripcionProvincia AS Provincia
                            FROM Sucursal s
                            INNER JOIN Provincia p ON s.Id_ProvinciaSucursal = p.Id_Provincia
                            WHERE 1=1";

            if (filtros.IdSucursal.HasValue)
            {
                consultaSQL += " AND s.Id_Sucursal = @idSucursal";
                parametros.Add(new SqlParameter("@idSucursal", filtros.IdSucursal));
            }

            if (!string.IsNullOrWhiteSpace(filtros.Provincia))
            {
                consultaSQL += " AND p.DescripcionProvincia LIKE @provincia";
                parametros.Add(new SqlParameter("@provincia", "%" + filtros.Provincia + "%"));
            }

            if (!string.IsNullOrWhiteSpace(filtros.NombreSucursal))
            {
                consultaSQL += " AND s.NombreSucursal LIKE @NombreSucursal";
                parametros.Add(new SqlParameter("@NombreSucursal", "%" + filtros.NombreSucursal + "%"));
            }

            if (filtros.IdDesde.HasValue)
            {
                consultaSQL += " AND s.Id_Sucursal >= @idDesde";
                parametros.Add(new SqlParameter("@idDesde", filtros.IdDesde));
            }

            if (filtros.IdHasta.HasValue)
            {
                consultaSQL += " AND s.Id_Sucursal <= @idHasta";
                parametros.Add(new SqlParameter("@idHasta", filtros.IdHasta));
            }

            DataTable dataTable = conexion.EjecutarSelect(consultaSQL, parametros.ToArray());

            return dataTable;
        }
    
        public static int EliminarSucursalPorId(int sucursalId)
        {
            consultaSQL = "DELETE FROM Sucursal WHERE Id_Sucursal = @idSucursal";
            SqlParameter[] parametro = { new SqlParameter("@idSucursal", sucursalId) };

            int filasAfectadas = conexion.EjecutarOperacion(consultaSQL, parametro);

            return filasAfectadas;
        }

        public static int EliminarSucursalPorNombre(string sucursalNombre)
        {
            consultaSQL = "DELETE FROM Sucursal WHERE NombreSucursal = @nombreSucursal ";
            SqlParameter[] parametro = { new SqlParameter("@nombreSucursal", sucursalNombre) };

            int filasAfectadas = conexion.EjecutarOperacion(consultaSQL, parametro);

            return filasAfectadas;
        }
    }
}