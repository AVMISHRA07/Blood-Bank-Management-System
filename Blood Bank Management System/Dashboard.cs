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
using System.Data.SqlClient;

namespace Blood_Bank_Management_System
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            GetData();
        }

        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-D5M3B259\SQLEXPRESS;Initial Catalog=BloodBankDb;Integrated Security=True;Pooling=False");

        private void GetData()
        {
            con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("Select count(*) from DonorTbl",con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            DonorLbl.Text = dt.Rows[0][0].ToString();

            SqlDataAdapter sda1 = new SqlDataAdapter("Select count(*) from TransferTbl", con);
            DataTable dt1 = new DataTable();
            sda1.Fill(dt1);
            TransferLbl.Text = dt1.Rows[0][0].ToString();

            SqlDataAdapter sda2 = new SqlDataAdapter("Select count(*) from EmployeeTbl", con);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            EmployeeLbl.Text = dt2.Rows[0][0].ToString();

            SqlDataAdapter sda3 = new SqlDataAdapter("Select Sum(BStock) from BloodTbl", con);
            DataTable dt3 = new DataTable();
            sda3.Fill(dt3);



            int BStock = Convert.ToInt32(dt3.Rows[0][0].ToString());


            TotalLbl.Text = "" + BStock;


            SqlDataAdapter sda4 = new SqlDataAdapter("Select BStock from BloodTbl where BGroup = '"+"O+"+"'", con);
            DataTable dt4 = new DataTable();
            sda4.Fill(dt4);
            OplusNumLbl.Text = dt4.Rows[0][0].ToString();
            double OplusPercentage = (Convert.ToDouble(dt4.Rows[0][0].ToString())/BStock) *100;
            OPlusProgress.Value = Convert.ToInt32(OplusPercentage);
            //Abplus group coding

            SqlDataAdapter sda5 = new SqlDataAdapter("Select BStock from BloodTbl where BGroup = '" + "AB+" + "'", con);
            DataTable dt5 = new DataTable();
            sda5.Fill(dt5);
            ABplusNumLbl.Text = dt5.Rows[0][0].ToString();
            double ABplusPercentage = (Convert.ToDouble(dt5.Rows[0][0].ToString()) / BStock) * 100;
            ABPlusProgress.Value = Convert.ToInt32(ABplusPercentage);


            SqlDataAdapter sda6 = new SqlDataAdapter("Select BStock from BloodTbl where BGroup = '" + "O-" + "'", con);
            DataTable dt6 = new DataTable();
            sda6.Fill(dt6);
            OminusNumLbl.Text = dt6.Rows[0][0].ToString();
            double OminusPercentage = (Convert.ToDouble(dt6.Rows[0][0].ToString()) / BStock) * 100;
            OminusProgress.Value = Convert.ToInt32(OminusPercentage);



            SqlDataAdapter sda7 = new SqlDataAdapter("Select BStock from BloodTbl where BGroup = '" + "AB-" + "'", con);
            DataTable dt7 = new DataTable();
            sda7.Fill(dt7);
            ABminusNumLbl.Text = dt7.Rows[0][0].ToString();
            double ABminusPercentage = (Convert.ToDouble(dt7.Rows[0][0].ToString()) / BStock) * 100;
            ABminusProgress.Value = Convert.ToInt32(ABminusPercentage);




            con.Close();
        }

        private void gunaGradientPanel1_Click(object sender, EventArgs e)
        {

        }

        private void gunaGradient2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gunaGradientPanel1_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void gunaGradient2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            GetData();

        }

        private void label2_Click(object sender, EventArgs e)
        {
            Donor Ob = new Donor();
            Ob.Show();
            this.Hide();
                 
        }

        private void label11_Click(object sender, EventArgs e)
        {

            DonateBlood Ob = new DonateBlood();
            Ob.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {

            ViewDonor Ob = new ViewDonor();
            Ob.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {

            Patient Ob = new Patient();
            Ob.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {

            ViewPatients Ob = new ViewPatients();
            Ob.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {

            BloodStock Ob = new BloodStock();
            Ob.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {

            BloodTransfert Ob = new BloodTransfert();
            Ob.Show();
            this.Hide();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

            Login Ob = new Login();
            Ob.Show();
            this.Hide();
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void OPlusProgress_Click(object sender, EventArgs e)
        {

        }

        private void ABPlusProgress_Click(object sender, EventArgs e)
        {

        }

        private void OminusProgress_Click(object sender, EventArgs e)
        {

        }

        private void ABminusProgress_Click(object sender, EventArgs e)
        {

        }

        private void TotalLbl_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void DonorLbl_Click(object sender, EventArgs e)
        {

        }
    }
}
