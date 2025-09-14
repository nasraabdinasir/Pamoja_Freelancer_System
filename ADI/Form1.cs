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
    public partial class landpagefr : Form
    {
        public landpagefr()
        {
            InitializeComponent();
        }

     

        // this line of code disables the buttons
        private void landpagefr_Load(object sender, EventArgs e)
        {
            btnfreelanc_pamoja.Enabled = false;
            btnclient_pamoja.Enabled = false;
            
            
        }

        // this lines of code enable the buttons
        private void cmbxsign_pamoja_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbxsign_pamoja.SelectedIndex == 0)
            {
                btnfreelanc_pamoja.Enabled = true;
            }
            if (cmbxsign_pamoja.SelectedIndex == 1)
            {
                btnclient_pamoja.Enabled = true;
            }
        }

        // this line of code connects the home page to the freelancers.
        private void btnfreelanc_pamoja_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Loading the Freelancers section", "Pamoja Gigs", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Freelancers logfree = new Freelancers();
            logfree.Show();

           
        }


        // this line of code connects the home page to the clients.
        private void btnclient_pamoja_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Loading the Freelancers section", "Pamoja Gigs", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Clients logclien = new Clients();
            logclien.Show();
        }

        private void btnlogin_pamoja_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Loading login section..", "Pamoja Gigs", MessageBoxButtons.OK);

            logsign loghm = new logsign();
            loghm.Show();

        }
    }
}
