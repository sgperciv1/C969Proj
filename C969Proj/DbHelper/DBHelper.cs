using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient; 

namespace C969Proj.DbHelper
{
    public class DBHelper

    {
        public static MySqlConnection connString;
        //get the connection for the database
        public void getConnection()
        {
             //connString = new MySqlConnection("server=localhost;database=client_schedule;uid=root;pwd=P@ssword!;");
            connString = new MySqlConnection("server=localhost;database=client_schedule;uid=root;pwd=P@ssword!;");
        }
        


    }
}
