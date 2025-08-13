using C969Proj.Models;
using C969Proj.Repositories;
using C969Proj.DbHelper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mysqlx.Resultset;

namespace C969Proj.Forms
{
    public partial class Main : Form
    {
       
        private LoginForm _loginForm;
        
        public AppointmentRespository _appointmentRespository;
        public User _user;
        public CustomerRespository _customerRespository;
        
        public Main()
        {
            InitializeComponent();
            _appointmentRespository = new AppointmentRespository();
            _customerRespository = new CustomerRespository();
            dgvAppoinment.ReadOnly = true;
            rbtnPacific.Checked = true;

        }
        public Main(LoginForm loginForm, User user)
        { 
            InitializeComponent();
            _loginForm = loginForm;
            _appointmentRespository = new AppointmentRespository();
            _user = user;
            dgvAppoinment.ReadOnly = true;
            rbtnPacific.Checked = true;
        }
        //close this form
       
        private void MainMenu_Load(object sender, EventArgs e)
        {
            PopulateDataTable();
            AutoSizeDGV();
            
            
        }
        // Generates a time list of hours from 8 AM to 5 PM 
        private List<DateTime> GenerateTimeListAndFormatTime()
        {
            List<DateTime> timeList = new List<DateTime>();
            
            TimeSpan startTime = new TimeSpan(8, 0, 0);
            TimeSpan endTime = new TimeSpan(17,0,0);
            TimeSpan add30Minutes = new TimeSpan(0, 30, 0);
            //get lsit of times

            for (TimeSpan currentTime = startTime; currentTime <= endTime; currentTime = currentTime + add30Minutes)
            {
                DateTime timeOfDate = DateTime.Today.Add(currentTime);
                timeList.Add(timeOfDate);

            }
            //format list
            
            return timeList;
           
        }
        // GENERATES A TIME LIST TO PUT INTO DATA TABLE
        private List<DateTime> GenerateSelectedTimeList()
        {
            DateTime selectedDate = calMainMenu.SelectionRange.Start;
            
            List<DateTime> timelist = new List<DateTime>();
            TimeSpan startTime = new TimeSpan(8, 0, 0);
            TimeSpan endTime = new TimeSpan(17, 0, 0);
            TimeSpan add30Minutes = new TimeSpan(0, 30, 0);
            for (TimeSpan selectedTime = startTime; selectedTime <= endTime; selectedTime = selectedTime + add30Minutes)
            { 
                DateTime currentDate = selectedDate.Add(selectedTime);
                timelist.Add(currentDate);
            }


            return timelist;

        }
        private void calMainMenu_DateChanged(object sender, DateRangeEventArgs e)
        {
            //DateTime selectedDate = calMainMenu.SelectionRange.Start;
            //Creates a dataTable to population the Data grid view
            List<Appointment> appointments = GenerateCurrentAppointments();
            List<DateTime> time_list = GenerateSelectedTimeList();
            
            DataTable dataTable = new DataTable("Appointments");
            //dataTable.Columns.Add("Date", typeof(DateTime));
            dataTable.Columns.Add("Time", typeof(DateTime));
            dataTable.Columns.Add("Appointment", typeof(string));


            foreach (DateTime time in time_list)
            {
                
                DataRow row = dataTable.NewRow();
                row["Time"] = time;
                dataTable.Rows.Add(row);
            }
            //dataTable.Columns["Date"].ColumnMapping = MappingType.Hidden;
            dgvAppoinment.DataSource = dataTable;
        }
        private void PopulateDataTable()
        {
            //Creates a dataTable to population the Data grid view
            
            List<DateTime> time_list = GenerateTimeListAndFormatTime();
            List<Appointment> appointment_list = _appointmentRespository.GetEntity();
            
            DataTable dataTable = new DataTable("Appointments");
     
            dataTable.Columns.Add("Time", typeof(DateTime));
            dataTable.Columns.Add("Appointment", typeof(Appointment));
            

            foreach (DateTime time in time_list)
            {
                DataRow row = dataTable.NewRow();
                row["Time"] = time;
                // row["Date"] = currentDate.ToString();
                dataTable.Rows.Add(row);

            }

            //dataTable.Columns["Date"].ColumnMapping = MappingType.Hidden;
            dgvAppoinment.DataSource = dataTable;
            

        }


        private void customersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var customer_form = new CustomerSelect();
            customer_form.Show();
        }

      
        private void AutoSizeDGV()
        {

            // Set your desired AutoSize Mode:
           dgvAppoinment.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
           dgvAppoinment.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
           //dgvAppoinment.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            // Now that DataGridView has calculated it's Widths; we can now store each column Width values.
            for (int i = 0; i <= dgvAppoinment.Columns.Count - 1; i++)
            {
                // Store Auto Sized Widths:
                int colw = dgvAppoinment.Columns[i].Width;

                // Remove AutoSizing:
                dgvAppoinment.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

                // Set Width to calculated AutoSize value:
                dgvAppoinment.Columns[i].Width = colw;

            }
        }
        private void btnCloseMainMenu_Click(object sender, EventArgs e)
        {
            this.Close();
            //_loginForm.Show();

        }

        //add new apopintment opens form with a blank slate

        private void btnAddAppoiontment_Click(object sender, EventArgs e)
        {
            var new_appointment = new AddEditAppointment();
            new_appointment.Show();

        }
        //edit appointment opens form with appoitment preloading into form
        private void btnEditAppointment_Click(object sender, EventArgs e)
        {
            var new_appointment = new AddEditAppointment();
            new_appointment.Show();

        }
        //delete selected appointment
        private void btnDeleteAppointment_Click(object sender, EventArgs e)
        {

        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GenerateReports generateForms = new GenerateReports();
            generateForms.Show();
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            //select
        }
        private List<Appointment> GenerateCurrentAppointments()
        { 

            var appointments = _appointmentRespository.GetEntity();
            //pass in current day to time list
            var time_list = GenerateSelectedTimeList();
            var current_day_appointments = new List<Appointment>();


            foreach (Appointment appointment in appointments)
            {
                //iterates through each time to find appo
                foreach (var time in time_list)
                {
                    if (appointment.Start == time)
                    {
                       current_day_appointments.Add(appointment);
                    }

                }

            }
            





            return current_day_appointments;
            
        }
           
    }
}
