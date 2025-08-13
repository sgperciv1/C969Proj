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
    public class CountryRepository
    {

        private DBHelper helper = new DBHelper();

        public CountryRepository()
        {
            helper.getConnection();
        }
        public List<Country> GetCountries()
        {
            List<Country> countriesList = new List<Country>();
            try
            {

                DBHelper.connString.Open();
                string sqlQuery = "SELECT * FROM country ORDER BY countryId ASC";
                using (MySqlCommand command = new MySqlCommand(sqlQuery, DBHelper.connString))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Country country = new Country();
                            country.Id = reader.GetInt32(0);
                            country.CountryName = reader.GetString(1);
                            country.createDate = reader.GetDateTime(2);
                            country.createdBy = reader.GetString(3);
                            country.lastUpdate = reader.GetDateTime(4);
                            country.lastUpdatedBy = reader.GetString(5);
                            countriesList.Add(country);
                        }

                    }


                }
                DBHelper.connString.Close();

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
            return countriesList;
        }

    }
}
