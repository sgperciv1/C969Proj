using C969Proj.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace C969Proj.Forms
{
    public partial class AddEditCustomer : Form
    // Grab all the Datas to compare. 
    {
        public AddEditCustomer()
        {
            InitializeComponent();
            btnSaveCustomer.Enabled = false;
            lblCustomer.Text = "New Customer";
        }
        //Edit Customer
        public AddEditCustomer(string customer)
        {

            var something = customer;
            lblCustomer.Text = "Edit Customer";
                
        }

        private void btnSaveCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                //Check if Country Exists
                //If country Exists move on
                //If City Exists in Table
                //If Address Exists move on
                //Check if Address exists
                //If Address exists than set address to
                

                //Save new Customer

                Customer new_customer = new Customer();
                Address customerAddress = new Address();
                Address customerCity = new Address();
                Country customerCountry = new Country();

               
                

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
            

        }

        private void btnCloserCustomer_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        //checks for valid fields 
        private bool checkFields()
        {
            bool validFields = false;

            if (!string.IsNullOrEmpty(txtbxCustomerName.Text) && !string.IsNullOrEmpty(txtbxCustomerAddress1.Text) 
                                                              && !string.IsNullOrEmpty(txtbxCustomerAddress2.Text)
                                                              && !string.IsNullOrEmpty(txtbxCustomerCity.Text)
                                                              && !string.IsNullOrEmpty(txtbxCustomerPostalCode.Text)
                                                              && !string.IsNullOrEmpty(txtbxCustomerCountry.Text)
                                                              && !string.IsNullOrEmpty(txtbxCustomerPhoneNumber.Text))

            {
                validFields = true; 
            }


            return validFields;
        }
        private void txtbxCustomerName_TextChanged(object sender, EventArgs e)
        {
            btnSaveCustomer.Enabled = checkFields();
        }

        private void txtbxCustomerAddress1_TextChanged(object sender, EventArgs e)
        {
            btnSaveCustomer.Enabled = checkFields();
        }

        private void txtbxCustomerAddress2_TextChanged(object sender, EventArgs e)
        {
            btnSaveCustomer.Enabled = checkFields();
        }

        private void txtbxCustomerCity_TextChanged(object sender, EventArgs e)
        {
            btnSaveCustomer.Enabled = checkFields();
        }

        private void txtbxCustomerPostalCode_TextChanged(object sender, EventArgs e)
        {
            btnSaveCustomer.Enabled = checkFields();
        }

        private void textCustomerCountry_TextChanged(object sender, EventArgs e)
        {
            btnSaveCustomer.Enabled = checkFields();
        }


        private void txtbxCustomerPhoneNumber_TextChanged(object sender, EventArgs e)
        {
            if(ContainsOnlyNumbersAndDashesLinq(txtbxCustomerPhoneNumber.Text) == true && checkFields() == true)
            {
                btnSaveCustomer.Enabled = true;
            }
            
        }

        private void AddEditCustomer_Load(object sender, EventArgs e)
        {

        }
       

        public static bool ContainsOnlyNumbersAndDashesLinq(string input)
        {
        if (string.IsNullOrEmpty(input))
        {
            return false; // Or true, depending on whether an empty string is considered valid.
        }
        return input.All(c => char.IsDigit(c) || c == '-');
        }
}
}
