using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MySql.Data.MySqlClient;
using System.Threading.Tasks;

namespace GimSirick
{
    static public class Conexion
    {
        private static string cadena =
            "server=localhost;port=3306;database=gimnasiodb;user=root;password=Taller2026.;";

        public static MySqlConnection Obtener()
        {
            return new MySqlConnection(cadena);
        }
    }
}
