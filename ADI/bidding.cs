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
    public partial class bidding : Form
    {
        public bidding()
        {
            InitializeComponent();
        }

        public string bidfree = "Data Source=DESKTOP-1K8ODTU;Initial Catalog=pamoja;Integrated Security=True";


        // this line of code disables the submit button
        private void bidding_Load(object sender, EventArgs e)
        {
            btnsubmit_bid.Enabled = false;

        }

        // this lines of code verify the user input
        private void btnverify_bid_Click(object sender, EventArgs e)
        {
            if(txtprjnme_bid.Text == "" && txtsocialID_bid.Text == "")
            {
                MessageBox.Show("Please fill the obligatory sections to continue", "Pamoja Gigs", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else if (txtprjcat_bid.Text != "" && txtsocialID_bid.Text != "")
            {
                MessageBox.Show("Submit button is enabled", "Pamoja Gigs", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnsubmit_bid.Enabled = true;

            }
        }

        // this lines of code append details to the rich text box
        private void btnsubmit_bid_Click(object sender, EventArgs e)
        {

            SqlConnection pmjcon = new SqlConnection(bidfree);
            pmjcon.Open();

            if (pmjcon.State == System.Data.ConnectionState.Open)
            {
                string p = "insert into tblprojets(ProjectName,ProjectCategory,ProjectDescription,Funding,SocialID)values('" + txtprjnme_bid.Text.ToString() + "', '" + txtprjcat_bid.Text.ToString() + "', '" + rtRecent_bids.Text.ToString() + "', '" + txtfunding_bid.Text.ToString() + "','" + txtsocialID_bid.Text.ToString() + "')";
                SqlCommand psql = new SqlCommand(p, pmjcon);

                psql.ExecuteNonQuery();




                MessageBox.Show("Updating projects status", "Pamoja Gigs", MessageBoxButtons.OK, MessageBoxIcon.Hand);

                rtRecent_bids.AppendText(("Pamoja Gigs \t") + "\n");
                rtRecent_bids.AppendText(("Project Name : \t" + (txtprjnme_bid.Text) + "\n"));
                rtRecent_bids.AppendText(("Project Category : \t" + (txtprjcat_bid.Text) + "\n"));
                rtRecent_bids.AppendText(("Funding : \t" + (txtfunding_bid.Text) + "\n"));
                rtRecent_bids.AppendText(("Timeline : \t" + (dtpend_bid.Value) + "\n"));

                txtprjnme_bid.Clear();
                txtsocialID_bid.Clear();
                txtprjcat_bid.Clear();
                txtfunding_bid.Clear();
                rtsolndesc_bid.Clear();

            }

        }

        private void btnreview_bid_Click(object sender, EventArgs e)
        {
            MessageBox.Show("System is loading the reviews section", "Pamoja Gigs", MessageBoxButtons.OK, MessageBoxIcon.Information);

            reviews rvwbd = new reviews();
            rvwbd.Show();
        }
    }
}
