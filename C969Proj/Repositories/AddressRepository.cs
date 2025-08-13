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
    public class AddressRepository
    {
        private DBHelper helper = new DBHelper();

        public AddressRepository()
        {
            helper.getConnection();
        }
        public List<Address> GetAddresses()
        {
            List<Address> addressList = new List<Address>();
            try
            {

                DBHelper.connString.Open();
                string sqlQuery = "SELECT * FROM address ORDER BY addressId ASC";
                using (MySqlCommand command = new MySqlCommand(sqlQuery, DBHelper.connString))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Address address = new Address();
                            address.Id = reader.GetInt32(0);
                            address.address1 = reader.GetString(1);
                            address.address2 = reader.GetString(2);
                            address.cityId = reader.GetInt32(3);
                            address.postalCode = reader.GetString(4);
                            address.phone = reader.GetString(5);
                            address.createDate = reader.GetDateTime(6);
                            address.createdBy = reader.GetString(7);
                            address.lastUpdate = reader.GetDateTime(8);
                            address.lastUpdatedBy = reader.GetString(9);
                            addressList.Add(address);
                        }

                    }


                }
                DBHelper.connString.Close();

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
            return addressList;
        }
    }
}

