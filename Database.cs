using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace StaffManager
{
    internal class Database
    {
        public SQLiteConnection con;
        public Database()
        {
            con = new SQLiteConnection("Data Source = staff.sqlite3");
            if (!File.Exists("./staff.sqlite3"))
            {
                SQLiteConnection.CreateFile("staff.sqlite3");
            }
        }
        public void openDb()
        {
            if (con.State != System.Data.ConnectionState.Open)
            {
                con.Open();
            }
        }
        public void closeDb()
        {
            if (con.State != System.Data.ConnectionState.Closed)
            {
                con.Close();
            }
        }

    }
}
