using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace Blood_Bank_Sys
{

    public partial class Reception : Form
    {
        SqlConnection con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=BloodBankSysDB;Integrated Security=True;");




        public Reception()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void btnDonors_Click(object sender, EventArgs e)
        {
            DonorsForm frm = new DonorsForm();
            frm.ShowDialog();
        }

        private void btnDonations_Click(object sender, EventArgs e)
        {
            DnationsForm DonationsForm = new DnationsForm();
            DonationsForm.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnStock_Click(object sender, EventArgs e)
        {
            BloodStockForm tockForm = new BloodStockForm();
            tockForm.ShowDialog();
        }

        private void btnRequests_Click(object sender, EventArgs e)
        {
            RequestsForm ReqForm = new RequestsForm();
            ReqForm.ShowDialog();
        }
    }
}
