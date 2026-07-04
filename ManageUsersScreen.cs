using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Common;
using DataBusinessUser;
using DataAccessLayer5;
using clsCurrentUser;
namespace BankManagementSystem
{
    public partial class frmUser: Form
    {
        clsBasnaUser Current = clsGlobal.CurrentUser;
        public frmUser()
        {
            InitializeComponent();
        }

        private void frmUser_Load(object sender, EventArgs e)
        {
            _RefreschContactsLast();
            lblTotalUser.Text = clsBasnaUser.GetUsersCount().ToString();
            pnlHeader.BackColor= ColorTranslator.FromHtml("#002D72");
            btnFindUser.BackColor = ColorTranslator.FromHtml("#2563EB");
            btnAddUser.BackColor = ColorTranslator.FromHtml("#16A34A");
            btnDeleteUser.BackColor = ColorTranslator.FromHtml("#F59E0B");
            btnUpdateUser.BackColor = ColorTranslator.FromHtml("#2563EB");
            btnShowAll.BackColor = ColorTranslator.FromHtml("#9CA3AF");
            if (!string.IsNullOrWhiteSpace(Current.ImagePath) && System.IO.File.Exists(Current.ImagePath))
            {
                pbUser.Image = Image.FromFile(Current.ImagePath);
            }
            else
            {
                pbUser.Image = Properties.Resources.user;
            }

        }
        private void _RefreschContactsLast()
        {
            dgvUsers.DataSource = clsBasnaUser.GetAllUsers();
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnFindUser_Click(object sender, EventArgs e)
        {

            DataTable Find = clsBasnaUser.GetUserWithPersonByUserName(txtSearch.Text);
            int i = 0;
            while (Find.Rows.Count > 0)
            {
                MessageBox.Show("✅ Found successfully");
                dgvUsers.DataSource = Find;
                i++;
                return;


            }
            if (Find.Rows.Count == 0)
            {
                MessageBox.Show("Account not found.");
                txtSearch.Text = "";
            }
           
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddNewUser(-1,-1);
            frm.ShowDialog();
            _RefreschContactsLast();
        }

        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            DataTable Find = clsBasnaUser.GetUserWithPersonByUserName(txtSearch.Text);
            if (Find.Rows.Count > 0)
            {
                dgvUsers.DataSource = Find;

                int UserID = Find.Rows[0]["UserID"] == DBNull.Value ? -1 : Convert.ToInt32(Find.Rows[0]["UserID"]);
                int personID = Find.Rows[0]["PersonID"] == DBNull.Value ? -1 : Convert.ToInt32(Find.Rows[0]["PersonID"]);

                if (UserID > 0 && personID > 0)
                {
                    Form frm = new frmAddNewUser(personID, UserID);
                    frm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Invalid user data.");
                }
            }
            else
            {
                MessageBox.Show("Account not found.");
                dgvUsers.DataSource = null;
            }


        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
                DataTable Find = clsBasnaUser.GetUserWithPersonByUserName(txtSearch.Text);
                int i = 0;
                while (Find.Rows.Count != i)
                {
                    dgvUsers.DataSource = Find;
                    i++;
                    int UserID = Convert.ToInt32(Find.Rows[0]["UserID"]);
                    int personID = Convert.ToInt32(Find.Rows[0]["PersonID"]);

                    if (clsBasnaUser.Delete(UserID))
                    {
                        if (clsBusinessLayer.clsBusinessPerson.Delete(personID))
                        {
                            MessageBox.Show("Contact Deleted Successfully");

                        }
                        else
                        {
                            MessageBox.Show("Contact is not deleted.");
                        }
                    }


                    else
                    {
                        MessageBox.Show("Please select a contact first.");
                    }

                }
            
            if (Find.Rows.Count == 0)
            {
                MessageBox.Show("Account not found.");
                dgvUsers.Text = "";
            }

            _RefreschContactsLast();
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            _RefreschContactsLast();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void lbTitle_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            this.Close();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            
            DataTable result = clsBasnaUser.SearchClientsByName(txtSearch.Text);

            if (result.Rows.Count > 0)
            {
                dgvUsers.DataSource = result;
            }
            else
            {
                dgvUsers.DataSource = null;
            }
        }

        private void txtSearch_MarginChanged(object sender, EventArgs e)
        {
            DataTable result = clsBasnaUser.SearchClientsByName(txtSearch.Text);

            if (result.Rows.Count > 0)
            {
                dgvUsers.DataSource = result;
            }
            else
            {
                dgvUsers.DataSource = null;
            }


        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
