using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.LinkLabel;

namespace Blood_Bank_Sys
{
    public partial class DonorsForm : Form
    {
        SqlConnection con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=BloodBankSysDB;Integrated Security=True;");
        int selectedId;
        int bloodGroupId = 0;
        public DonorsForm()
        {
            InitializeComponent();
            

        }
       
        void LoadData()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Donors", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridVieDonors.DataSource = dt;
        }
        private void btnBackDNR_Click(object sender, EventArgs e)
        {
            Close();
        }

        void LoadBloodGroups()
        {
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT Group_ID, Group_Name FROM Blood_Groups", con);
            SqlDataReader dr = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(dr);

            comboBoxBloodType.DataSource = dt;
            comboBoxBloodType.DisplayMember = "Group_Name"; 
            comboBoxBloodType.ValueMember = "Group_ID"; 

            con.Close();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAddDonors_Click(object sender, EventArgs e)
        {
            if ( string.IsNullOrWhiteSpace(txtFullName.Text) ||
           string.IsNullOrWhiteSpace(txtPhone.Text) ||
          string.IsNullOrWhiteSpace(comboBoxBloodType.Text) ||
           string.IsNullOrWhiteSpace(comboBoxGender.Text))
            {
                MessageBox.Show("يرحئ تعبيه جميع الحقول قبل الاضافه.");

                return;
            }
       

            switch (comboBoxBloodType.Text)
            {
                case "A+": bloodGroupId = 1; break;
                case "A-": bloodGroupId = 2; break;
                case "B+": bloodGroupId = 3; break;
                case "B-": bloodGroupId = 4; break;
                case "O+": bloodGroupId = 5; break;
                case "O-": bloodGroupId = 6; break;
                case "AB+": bloodGroupId = 7; break;
                case "AB-": bloodGroupId = 8; break;
                default: bloodGroupId = 1; break; 
            }

            string query = "INSERT INTO Donors ( Full_Name, Contact_Number, Gender, Group_ID) VALUES ( @name, @phone, @gender, @bloodId)";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@name", txtFullName.Text);
            cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@gender", comboBoxGender.Text);
            cmd.Parameters.AddWithValue("@bloodId", bloodGroupId); 

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("تمت الإضافة بنجاح");
            con.Open();

          
        }

        private void dataGridVieDonors_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Donors", con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridVieDonors.DataSource = dt;
        }

        private void DonorsForm_Load(object sender, EventArgs e)
        {

            comboBoxBloodType.Items.Add("A+");
            comboBoxBloodType.Items.Add("A-");
            comboBoxBloodType.Items.Add("B+");
            comboBoxBloodType.Items.Add("B-");
            comboBoxBloodType.Items.Add("AB+");
            comboBoxBloodType.Items.Add("AB-");
            comboBoxBloodType.Items.Add("O+");
            comboBoxBloodType.Items.Add("O-");


            comboBoxGender.Items.Add("Male");
            comboBoxGender.Items.Add("Female");


            comboBoxBloodType.SelectedIndex = 0;
            comboBoxGender.SelectedIndex = 0;

            LoadBloodGroups();
            LoadData();
        }

        private void dataGridVieDonors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridVieDonors.Rows[e.RowIndex];

                selectedId = Convert.ToInt32(row.Cells["Donor_ID"].Value);

                txtFullName.Text = row.Cells["Full_Name"].Value.ToString();
                txtPhone.Text = row.Cells["Contact_Number"].Value.ToString();
                comboBoxGender.Text = row.Cells["Gender"].Value.ToString();
                comboBoxBloodType.Text = row.Cells["Group_ID"].Value.ToString();
            }
        }

        private void btnUpdateDonors_Click(object sender, EventArgs e)
        {
            

            if ( string.IsNullOrWhiteSpace(txtFullName.Text) ||
            string.IsNullOrWhiteSpace(txtPhone.Text) ||
           string.IsNullOrWhiteSpace(comboBoxBloodType.Text) ||
            string.IsNullOrWhiteSpace(comboBoxGender.Text))
            {
                MessageBox.Show("يرحئ اختيار الشخص اولا قبل التعديل.");

                return;
            }
           
            switch (comboBoxBloodType.Text)
            {
                case "A+": bloodGroupId = 1; break;
                case "A-": bloodGroupId = 2; break;
                case "B+": bloodGroupId = 3; break;
                case "B-": bloodGroupId = 4; break;
                case "O+": bloodGroupId = 5; break;
                case "O-": bloodGroupId = 6; break;
                case "AB+": bloodGroupId = 7; break;
                case "AB-": bloodGroupId = 8; break;
                default: bloodGroupId = 1; break; 
            }
            DialogResult result = MessageBox.Show(
       "هل تريد حفظ التعديلات؟",
       "تأكيد التعديل",
       MessageBoxButtons.YesNo,
       MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                "UPDATE Donors SET Full_Name=@name, Contact_Number=@phone, Group_ID=@bloodId, Gender=@gender WHERE Donor_ID=@id", con);

                cmd.Parameters.AddWithValue("@id", selectedId);
                cmd.Parameters.AddWithValue("@name", txtFullName.Text);
                cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                cmd.Parameters.AddWithValue("@bloodId", bloodGroupId);
                cmd.Parameters.AddWithValue("@gender", comboBoxGender.Text);

                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show(selectedId.ToString());
                MessageBox.Show("تم التحديث");
                LoadData();
            }
            else
            {
                MessageBox.Show("تم إلغاء التعديل");
            }
        }

        private void btnDeletDonors_Click(object sender, EventArgs e)
        {
             if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
            string.IsNullOrWhiteSpace(txtPhone.Text) ||
           string.IsNullOrWhiteSpace(comboBoxBloodType.Text) ||
            string.IsNullOrWhiteSpace(comboBoxGender.Text))
            {
                MessageBox.Show("يرحئ اختيار الشخص اولا قبل الحذف.");

                return;
            }
            DialogResult result = MessageBox.Show(
      "هل أنت متأكد من حذف هذا المتبرع؟",
      "تأكيد الحذف",
      MessageBoxButtons.YesNo,
      MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("DELETE FROM Donors WHERE Donor_ID=@id", con);
                cmd.Parameters.AddWithValue("@id", selectedId);

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("تم الحذف");
                LoadData();
            }
            else
            {
                MessageBox.Show("تم إلغاء الحذف");
            }
        }
    }
}
