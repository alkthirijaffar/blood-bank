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

        public DonorsForm()
        {
            InitializeComponent();
            

        }
        int selectedId;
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

            SqlCommand cmd = new SqlCommand("SELECT Id, BloodType FROM BloodGroups", con);
            SqlDataReader dr = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(dr);

            comboBoxBloodType.DataSource = dt;
            comboBoxBloodType.DisplayMember = "BloodType"; // للمستخدم
            comboBoxBloodType.ValueMember = "Id"; // الربط الحقيقي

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
            // 1. تعريف متغير لتخزين رقم الفصيلة
            int bloodGroupId = 0;

            // 2. تحويل النص المختار إلى رقم (تأكد من مطابقة الأرقام لما هو موجود في جدول الفصائل عندك)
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
                default: bloodGroupId = 1; break; // قيمة افتراضية في حال لم يتم الاختيار
            }

            // 3. إعداد الاستعلام
            string query = "INSERT INTO Donors ( Full_Name, Contact_Number, Gender, Group_ID) VALUES ( @name, @phone, @gender, @bloodId)";
            SqlCommand cmd = new SqlCommand(query, con);

            // 4. إضافة البارامترات (لاحظ أننا نرسل المتغير bloodGroupId الذي هو رقم)
            cmd.Parameters.AddWithValue("@name", txtFullName.Text);
            cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@gender", comboBoxGender.Text);
            cmd.Parameters.AddWithValue("@bloodId", bloodGroupId); // هنا نرسل الرقم وليس النص

            // 5. التنفيذ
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

           
            LoadData();
        }

        private void dataGridVieDonors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           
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
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "UPDATE Donors SET FullName=@name, Phone=@phone, BloodGroup=@blood, Gender=@gender WHERE Id=@id", con);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@name", txtFullName.Text);
            cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@blood", comboBoxBloodType.SelectedValue);
            cmd.Parameters.AddWithValue("@gender", comboBoxGender.SelectedValue);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("تم التعديل");
            LoadData();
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
            con.Open();

            SqlCommand cmd = new SqlCommand("DELETE FROM Donors WHERE Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("تم الحذف");
            LoadData();
        }
    }
}
