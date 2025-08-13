using C969Proj.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace C969Proj.Repositories
{
    public class CustomerRespository
    {
        private readonly string connstring = "server=localhost;uid=root;pwd=P@ssword!;database=client_schedule;";

        public List<Customer> GetCustomers()
        { 
            List<Customer> customers = new List<Customer>();

            try
            {
               
                using (MySqlConnection connection = new MySqlConnection(connstring))
                {

                    connection.Open();

                    string sql = "SELECT * FROM customer ORDER BY customerId DESC";
                    using (MySqlCommand command = new MySqlCommand(sql, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            { 
                               Customer customer = new Customer();
                                customer.Id = reader.GetInt32(0);
                                customer.Name = reader.GetString(1);
                                customer.AddressId = reader.GetInt32(2);
                                customer.Active = reader.GetInt32(3);
                                customer.createDate = reader.GetDateTime(4);
                                customer.createdBy = reader.GetString(5);
                                customer.lastUpdate = reader.GetDateTime(6);
                                customer.lastUpdatedBy = reader.GetString(7);
                                customers.Add(customer);

                            }
                        }
                    }
                    connection.Close();
                }
                
                

            }
            catch (Exception ex)
            {

                MessageBox.Show("Exception: " + ex.ToString());
            }



            return customers;
        }



    }
}
