using C969Proj.DbHelper;
using C969Proj.Interfaces;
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
    public class AppointmentRespository
    {
        private DBHelper helper = new DBHelper();
        
        public AppointmentRespository()
        {
            helper.getConnection();  
        }
        //: IDBFunctions<T>
        
        

        public void AddEntity()
        {
            Console.WriteLine("Add Appointment");
        }

        public void DeleteEntity()
        {
            Console.WriteLine("Delete the appointment");
        }
        public void FindEntity()
        {
            Console.WriteLine("Find the Entity");
        }
        public void UpdateEntity()
        {
            Console.WriteLine("UPdate the entry");
        }

        // Get appointments
        public List<Appointment> GetAppointments()
        {
            List<Appointment> appointments = new List<Appointment>();
            try
            {
                
                DBHelper.connString.Open();
                string sqlQuery = "SELECT * FROM appointment ORDER BY appointmentId ASC";
                using (MySqlCommand command = new MySqlCommand(sqlQuery, DBHelper.connString))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Appointment appointment = new Appointment();
                            appointment.Id = reader.GetInt32(0);
                            appointment.CustomerId = reader.GetInt32(1);
                            appointment.UserId = reader.GetInt32(2);
                            appointment.Title = reader.GetString(3);
                            appointment.Description = reader.GetString(4);
                            appointment.Location = reader.GetString(5);
                            appointment.Contact = reader.GetString(6);
                            appointment.Type = reader.GetString(7);
                            appointment.Url = reader.GetString(8);
                            appointment.Start = reader.GetDateTime(9);
                            appointment.End = reader.GetDateTime(10);
                            appointment.createDate = reader.GetDateTime(11);
                            appointment.createdBy = reader.GetString(12);
                            appointment.lastUpdate = reader.GetDateTime(13);
                            appointment.lastUpdatedBy = reader.GetString(14);

                            appointments.Add(appointment);


                        }

                    }
                    

                }
                DBHelper.connString.Close();

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
            return appointments;
        }        

        
    }
}
