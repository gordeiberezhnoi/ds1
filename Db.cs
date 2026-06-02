using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace demo_berezhnoi
{
    internal class Db
    {
        public const string ConnectDB = 
            "Server=127.0.0.1;Port=3306;" +
            "Database=furniture_store;Uid=root;pwd=;" +
            "Allow Zero Datetime=True;" +
            "Convert Zero Datetime=True;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectDB);
        }
    }
}
