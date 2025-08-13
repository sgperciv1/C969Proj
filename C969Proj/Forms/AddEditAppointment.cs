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
    public partial class AddEditAppointment : Form
    {
        public AddEditAppointment()
        {
            InitializeComponent();
        }

        private void btnCloserCustomer_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
