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

namespace ADI
{
    public partial class Freelancers : Form
    {
        public Freelancers()
        {
            InitializeComponent();
        }

        public string pmjsrtg = "Data Source=DESKTOP-1K8ODTU;Initial Catalog=pamoja;Integrated Security=True";

        // this lines of code check the status of the textboxes
        private void btncreate_freebtncreate_free_Click(object sender, EventArgs e)
        {
            SqlConnection pmjcon =new SqlConnection(pmjsrtg);
            pmjcon.Open();

            if(pmjcon.State == System.Data.ConnectionState.Open)
            {
                string p = "insert into tblfreelancers(FirstName,LastName,SocialID,Username,Phone,Password,ConfirmPassword)values('" + txtfname_per.Text.ToString() + "', '" + lname_per.Text.ToString() + "', '" + txtsocial_per.Text.ToString() + "', '" + txtuser_per.Text.ToString() + "','" + txtphone_per.Text.ToString() + "', '" + txtpssd_per.Text.ToString() + "','" + txtconfpssd_per.Text.ToString() + "')";
                SqlCommand psql = new SqlCommand(p,pmjcon);

                psql.ExecuteNonQuery();


            }

            if (txtfname_per.Text == "" && lname_per.Text == "" && txtsocial_per.Text == "" && txtpssd_per.Text == "" && txtconfpssd_per.Text == "")
            {
                MessageBox.Show("Please insert details to continue", "Pamoja Gigs", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
            }
            else if (chkbxterms_per.Checked == false)
            {
                MessageBox.Show("Please agree to the terms and conditions to continue", "Pamoja Gigs", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else if (chkbxterms_per.Checked == true)
            {
                MessageBox.Show("Your professional profile has been updated successfuly ", "Pamoja Gigs", MessageBoxButtons.OK, MessageBoxIcon.Hand);

                txtfname_per.Clear();
                lname_per.Clear();
                txtsocial_per.Clear();
                txtuser_per.Clear();
                txtphone_per.Clear();
                txtpssd_per.Clear();
                txtconfpssd_per.Clear();


            }

        }

        // this line of code clears the hold text when a user clicks on the textbox
        private void txtsocial_per_Click(object sender, EventArgs e)
        {
            txtsocial_per.Clear();
            txtphone_per.Clear();
        }

        // this lines of code clear the textboxes
        private void btnclear_free_Click(object sender, EventArgs e)
        {
            if (txtfname_per.Text != "" || lname_per.Text != "" || txtsocial_per.Text != "" || txtuser_per.Text != "" || txtphone_per.Text != "" || txtpssd_per.Text != "" || txtconfpssd_per.Text != "")
            {
                MessageBox.Show("System is clearing the data", "Pamoja Gigs", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtfname_per.Clear();
                lname_per.Clear();
                txtsocial_per.Clear();
                txtuser_per.Clear();
                txtphone_per.Clear();
                txtpssd_per.Clear();
                txtconfpssd_per.Clear();

            }
        }

        // this lines of code link the freelancers form and the projects form
        private void btnprojects_free_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Loading the projects section", "Pamoja Gigs", MessageBoxButtons.OK, MessageBoxIcon.Hand);

            projects freeprojt = new projects();
            freeprojt.Show();

        }

        // this lines of code add the information to the my data section
        private void btnpreview_free_Click(object sender, EventArgs e)
        {
            if(txtskill_pro.Text == "" || txtexpert_pro.Text == "" || txtport_pro.Text == "" || txtdescrp_pro.Text == "")
            {
                MessageBox.Show("Please insert the data to continue", "Pamoja Gigs", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txtskill_pro.Text != "" || txtexpert_pro.Text != "" || txtport_pro.Text != "" || txtdescrp_pro.Text != "")


                MessageBox.Show("Adding your professional data", "Pamoja Gigs", MessageBoxButtons.OK, MessageBoxIcon.Information);

            rtData_free.AppendText(("Pamoja Gigs \t") + "\n");
            rtData_free.AppendText(("Skill : \t" + (txtskill_pro.Text) + "\n"));
            rtData_free.AppendText(("Expert : \t" + (txtexpert_pro.Text) + "\n"));
            rtData_free.AppendText(("Portfolio : \t" + (txtport_pro.Text) + "\n"));
            rtData_free.AppendText(("Description : \t" + (txtdescrp_pro.Text) + "\n"));

        }

        // this line of code connects the freelancer form and the bidding form
        private void btnbidding_free_Click(object sender, EventArgs e)
        {
            MessageBox.Show("System loading the bidding section", "Pamoja Gigs", MessageBoxButtons.OK, MessageBoxIcon.Information);

            bidding bidfre = new bidding();
            bidfre.Show();
        }

        private void Freelancers_Load(object sender, EventArgs e)
        {

        }
    }
}
