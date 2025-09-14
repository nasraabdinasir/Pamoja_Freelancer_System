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
    public partial class projects : Form
    {
        public projects()
        {
            InitializeComponent();
        }

        private void btnadd_proj_Click(object sender, EventArgs e)
        {
            if (txtproj_pro.Text == "") 
            {
                MessageBox.Show("Please verify user to proceed", "Pamoja Gigs", MessageBoxButtons.OK);
            }
            else if (txtproj_pro.Text != "")
            {
                MessageBox.Show("Inserting the project details", "Pamoja Gigs", MessageBoxButtons.OK);

                dtgrd_projects.Rows.Add(txtprojID_projs.Text, txtprojname_proj.Text, dtpproj_pro.Value, cmbsector_proj.SelectedIndex);



            }
        }

        // this lines of code delete the data from the datagridview
        private void btndelete_projs_Click(object sender, EventArgs e)
        {
            if(dtgrd_projects.SelectedRows.Count > 0 )
            {
                dtgrd_projects.Rows.RemoveAt(this.dtgrd_projects.SelectedRows[0].Index);
            }
            else
            {
                MessageBox.Show("Select a row to be deleted", "Pamoja Gigs", MessageBoxButtons.OK);
            }
        }

        private void btnexit_proj_Click(object sender, EventArgs e)
        {
            MessageBox.Show("System is exiting", "Pamoja Gigs", MessageBoxButtons.OK);

            landpagefr lanproj = new landpagefr();

            lanproj.Show();
        }
    }
}
