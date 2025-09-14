using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ADI
{
    public partial class reviews : Form
    {
        public reviews()
        {
            InitializeComponent();
        }

        // this line of code adds reviews to the data grid view
        private void btnreviews_rev_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Adding your review", "Pamoja Gigs", MessageBoxButtons.OK, MessageBoxIcon.Hand);

            dtgd_reviews.Rows.Add(txtcliusrnme_reviews.Text, txtprojname_reviews.Text, txtreviews_revw.Text, txtcomments_reviews.Text);

        }

        // this line of code connects this form to the projects form
        private void btnproj_reviews_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Loading the projects section", "Pamoja Gigs", MessageBoxButtons.OK, MessageBoxIcon.Information);

            projects projrev = new projects();
            projrev.Show();


        }

        // this line of code exits the application
        private void btnexit_reviews_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Application is exiting..", "Pamoja Gigs", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            Application.Exit();
        }
    }
}
