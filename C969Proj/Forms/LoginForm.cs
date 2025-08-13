using C969Proj.Models;
using C969Proj.Forms;
using C969Proj.DbHelper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Globalization;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace C969Proj
{
    public partial class LoginForm : Form
    {
      

        
        DBHelper helper = new DBHelper();
        public LoginForm()
        {
            InitializeComponent();
            helper.getConnection();
           
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            User current_user = new User();
            var username = txtbxUsername.Text.Trim();
            var password = txtbxPassword.Text.Trim();
            bool correct_login;
            var logger = new Logger();


            try
            {
                
                DBHelper.connString.Open();
                string sql = $"select userName, password from user where userName = '{txtbxUsername.Text}' ";
                MySqlCommand cmd = new MySqlCommand(sql, DBHelper.connString);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    
                    current_user.userName = reader["userName"].ToString();
                    current_user.password = reader["password"].ToString();
                }
                if (username == current_user.userName && password == current_user.password)
                {
                    MessageBox.Show("Login was successful!");
                    
                    this.Hide();
                    txtbxPassword.Text = "";
                    txtbxUsername.Text = "";
                    logger.Log(reader["userName"].ToString());
                    reader.Close();
                    DBHelper.connString.Close();
                    Main main = new Main(this, current_user);
                    main.Show();
                }
                else
                {
                    MessageBox.Show("The Creditials you entered are incorrect, try again.");
                    DBHelper.connString.Close();
                }
                    //write userName to Logger

                

            }
            catch (MySqlException ex)
            {
                MessageBox.Show(ex.ToString());
            }  
        }

        private void btnCancelLogin_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            
        }


        
        

        private void RadioButtonEN_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
