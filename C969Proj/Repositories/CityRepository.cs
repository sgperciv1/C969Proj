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
    public class CityRepository
    {
        private DBHelper helper = new DBHelper();

        public CityRepository()
        {
            helper.getConnection();
        }
        public List<City> GetCities()
        {
            List<City> citiesList = new List<City>();
            try
            {

                DBHelper.connString.Open();
                string sqlQuery = "SELECT * FROM city ORDER BY cityId ASC";
                using (MySqlCommand command = new MySqlCommand(sqlQuery, DBHelper.connString))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            City cities = new City();
                            cities.Id = reader.GetInt32(0);
                            cities.CityName = reader.GetString(1);
                            cities.CountryId = reader.GetInt32(2);
                            cities.createDate = reader.GetDateTime(3);
                            cities.createdBy = reader.GetString(4);
                            cities.lastUpdate = reader.GetDateTime(4);
                            cities.lastUpdatedBy = reader.GetString(6);
                            citiesList.Add(cities);
                        }

                    }


                }
                DBHelper.connString.Close();

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
            return citiesList;
        }
    }
}

