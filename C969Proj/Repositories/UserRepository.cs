using C969Proj.DbHelper;
using C969Proj.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace C969Proj.Repositories
{
    
    public class UserRepository
    {
        private DBHelper helper = new DBHelper();

        public UserRepository()
        {
            helper.getConnection();
        }
        public List<User> GetCountries()
        {
            List<User> usersList = new List<User>();
            try
            {

                DBHelper.connString.Open();
                string sqlQuery = "SELECT * FROM user ORDER BY countryId ASC";
                using (MySqlCommand command = new MySqlCommand(sqlQuery, DBHelper.connString))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            User user = new User();
                            user.Id = reader.GetInt32(0);
                            user.userName = reader.GetString(1);
                            user.password = reader.GetString(2);
                            user.active = reader.GetInt32(3);
                            user.createDate = reader.GetDateTime(4);
                            user.createdBy = reader.GetString(5);
                            user.lastUpdate = reader.GetDateTime(6);
                            user.lastUpdatedBy = reader.GetString(7);
                            usersList.Add(user);
                        }

                    }


                }
                DBHelper.connString.Close();

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
            return usersList;
        }

    }
}
