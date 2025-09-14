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



namespace ADI
{
    public partial class logsign : Form
    {
        public logsign()
        {
            InitializeComponent();
        }
        public string logfree = "Data Source=DESKTOP-1K8ODTU;Initial Catalog=pamoja;Integrated Security=True";


        // this line of code connects the login form and the login form
        private void btnfree_logsig_Click(object sender, EventArgs e)
        {
            string Username, Password;

            Username = txtusrnme_logsig.Text;
            Password = txtpssde_logsig.Text;

            try
            {
                string logqury = "SELECT * FROM tblfreelancers WHERE Username = '"+txtusrnme_logsig.Text+"' AND Password = '"+txtpssde_logsig.Text+"'";
                SqlDataAdapter frt = new SqlDataAdapter(logqury, logfree );
                
                DataTable gty = new DataTable();
                frt.Fill( gty );

                if(gty .Rows.Count > 0) 
                {

                    Username = txtusrnme_logsig.Text;
                    Password= txtpssde_logsig.Text;

                    projects prjcnt = new projects();
                    prjcnt.Show();

                }

            }
            catch
            {

            }
            finally
            {


            }

            if (txtusrnme_logsig.Text == "" && txtpssde_logsig.Text == "")
            {
                MessageBox.Show("Please insert details to continue", "Pamoja Gigs", MessageBoxButtons.OK);


            }
            if (txtusrnme_logsig.Text != ""  && txtpssde_logsig.Text != "")
            {
                MessageBox.Show("Please insert details to continue", "Pamoja Gigs", MessageBoxButtons.OK);


                
            }

        }

        // this line of code connects the clients form and the login page
        // this line of code add user information to the database and verifies it
        private void btnclient_logsig_Click(object sender, EventArgs e)
        {

            string Username, Password;

            Username = txtusrnme_logsig.Text;
            Password = txtpssde_logsig.Text;

            try
            {
                string logqury = "SELECT * FROM tblclient WHERE Username = '" + txtusrnme_logsig.Text + "' AND Password = '" + txtpssde_logsig.Text + "'";
                SqlDataAdapter frt = new SqlDataAdapter(logqury, logfree);

                DataTable gty = new DataTable();
                frt.Fill(gty);

                if (gty.Rows.Count > 0)
                {

                    Username = txtusrnme_logsig.Text;
                    Password = txtpssde_logsig.Text;

                    Clients clntlog = new Clients();
                    clntlog.Show();

                }

            }
            catch
            {

            }
            finally
            {


            }

            if (txtusrnme_logsig.Text == "" && txtpssde_logsig.Text == "")
            {
                MessageBox.Show("Please insert details to continue", "Pamoja Gigs", MessageBoxButtons.OK);


            }
            if (txtusrnme_logsig.Text != "" && txtpssde_logsig.Text != "")
            {
                MessageBox.Show("Please insert details to continue", "Pamoja Gigs", MessageBoxButtons.OK);


               
            }

            
        }

        // this line of code connects the login page and the landing page
        private void btnhome_logsig_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Homepage loading", "Pamoja Gigs", MessageBoxButtons.OK);

            landpagefr lolan = new landpagefr();
            lolan.Show();

        }
    }
}
