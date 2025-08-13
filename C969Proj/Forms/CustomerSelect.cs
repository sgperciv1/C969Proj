using C969Proj.Repositories;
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
    public partial class CustomerSelect : Form
    {
        public CustomerRespository CustomerRespository { get; set; }
        public CustomerSelect()
        {
            CustomerRespository = new CustomerRespository();
            InitializeComponent();
            dgvCustomers.DataSource = CustomerRespository.GetCustomers();
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            AddEditCustomer addEditCustomer = new AddEditCustomer();
            addEditCustomer.Show();
        }

        private void btnEditCustomerName_Click(object sender, EventArgs e)
        {

        }

        private void btnDeleteCustomer_Click(object sender, EventArgs e)
        {

        }

        private void btnCloserCustomer_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void CustomerSelect_Load(object sender, EventArgs e)
        {
            
        }
    }
}
