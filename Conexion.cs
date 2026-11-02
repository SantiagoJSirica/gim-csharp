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
        private static string cadena = Secretos.CadenaConexion;

        public static MySqlConnection Obtener()
        {
            return new MySqlConnection(cadena);
        }
    }
}
