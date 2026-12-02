using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace bancouh1.Capa_Logica
{
    public class DBconn
    {
        public static SqlConnection obtenerConexion()
        {
            var entry = ConfigurationManager.ConnectionStrings["conexion"];
            if (entry == null || string.IsNullOrWhiteSpace(entry.ConnectionString))
            {
                throw new InvalidOperationException("No se encontró la cadena de conexión 'conexion' en Web.config.");
            }

            SqlConnection conexion = new SqlConnection(entry.ConnectionString);
            conexion.Open();
            return conexion;
        }
    }
}