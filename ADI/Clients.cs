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
    public partial class Clients : Form
    {
        public Clients()
        {
            InitializeComponent();
        }

        public string clisrtg = "Data Source=DESKTOP-1K8ODTU;Initial Catalog=pamoja;Integrated Security=True";

        private void btnfreelancers_client_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Loading freelancers section", "Pamoja Gigs", MessageBoxButtons.OK);

            bidding freecli = new bidding();
            freecli.Show();
        }

        // this line of code updates the clients details in the database
        private void btnupdate_client_Click(object sender, EventArgs e)
        {
            SqlConnection clicon = new SqlConnection(clisrtg);
            clicon.Open();

            if (clicon.State == System.Data.ConnectionState.Open)
            {
                string c = "insert into tblclient(Alias,Phone,Email,PaymentMode,Account,Passcode)values('" + txtalias_client.Text.ToString() + "', '" + txtphone_client.Text.ToString() + "', '" + txtemail_clients.Text.ToString() + "', '" + cmbxpaymode_cli.SelectedValue + "','" + txtaccnt_cli.Text.ToString() +"', '"+txtpsscde_cli.Text.ToString()+"')";
                SqlCommand psql = new SqlCommand(c, clicon);

                psql.ExecuteNonQuery();

                MessageBox.Show("Data updated successfuly!", "Pamoja Gigs", MessageBoxButtons.OK);

            }

            if (txtalias_client.Text != "" && txtphone_client.Text != "" && txtemail_clients.Text != "" && txtaccnt_cli.Text != "")
            {
                MessageBox.Show("Updating personal details", "Pamoja Gigs", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtalias_client.Clear();
                txtphone_client.Clear();
                txtemail_clients.Clear();
                txtaccnt_cli.Clear();


            }
            else if (txtalias_client.Text == "" || txtphone_client.Text == "" || txtemail_clients.Text == "" || txtaccnt_cli.Text == "")
            {
                MessageBox.Show("Please insert information in the missing field to continue", "Pamoja Gigs", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        // this line of code add the details to the datagrid view table
        private void btndraft_clients_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Adding the draft to the system", "Pamoja Gigs", MessageBoxButtons.OK, MessageBoxIcon.Information);

            dtgd_clients.Rows.Add(txtcategory_client.Text, txtdescrp_client.Text, txtsdate_client.Text, txtedate_client.Text, txtbudget_client.Text);

        }

        private void btnshare_client_Click(object sender, EventArgs e)
        {
            
        }

        // this line of code links the clients form and the bidding section
        private void btnreviews_clients_Click(object sender, EventArgs e)
        {
            bidding bidcli = new bidding();
            bidcli.Show();

        }

        // this line of code deletes data from the data grid view
        private void btndelete_client_Click(object sender, EventArgs e)
        {
            if(dtgd_clients.SelectedRows.Count > 0)
            {
                dtgd_clients.Rows.RemoveAt(this.dtgd_clients.SelectedRows[0].Index);

            }
            else
            {
                MessageBox.Show("Select a row to be deleted", "Pamoja Gigs", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
    }
}
