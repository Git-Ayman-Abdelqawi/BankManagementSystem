using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using DataBusinessUser;
using System.Windows.Forms;
using DataAccessLayer5;
using DataBusinessUser;
using clsCurrentUser;
using System.IO;

using System.Security.Principal;


namespace BankManagementSystem
{
    public partial class frmAddNewUser: Form
    {
       public enum enMode { AddNew=0,Update=1};
        public enMode Mode = enMode.AddNew;
        int PersonID, UserID;
        clsBusinessLayer.clsBusinessPerson _Person;
        clsBasnaUser _User;
        public frmAddNewUser(int PersonID,int UserID)
        {
            InitializeComponent();
            this.PersonID = PersonID;
            this.UserID = UserID;
            if (PersonID == -1 && UserID == -1)
                Mode = enMode.AddNew;
            else
                Mode = enMode.Update;
        }

        private void LoadUserImage(string imagePath)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
                {
                    picEmage.Image = Image.FromFile(imagePath);
                }
                else
                {
                    picEmage.Image = Properties.Resources.user;
                }
            }
            catch
            {
                picEmage.Image = Properties.Resources.user;
            }
        }

        private void _Lode()
        {
            if (Mode == enMode.AddNew)
            {
                lbTitle.Text = "&Add New User ";
                _Person = new clsBusinessLayer.clsBusinessPerson(); // ✅ صح
                _User = new clsBasnaUser();
                return;
            }

            _Person = clsBusinessLayer.clsBusinessPerson.FindPerson(PersonID);
            _User = clsBasnaUser.Find(UserID);

            if (_Person == null || _User == null)
            {
                MessageBox.Show("User or Person not found!");
                return;
            }

            lbTitle.Text = "&Update User Screen ";

            txtFirstName.Text = string.IsNullOrEmpty(_Person.FirstName) ? "" : _Person.FirstName;
            txtLastName.Text = string.IsNullOrEmpty(_Person.LastName) ? "" : _Person.LastName;
            txtEmail.Text = string.IsNullOrEmpty(_Person.Email) ? "" : _Person.Email;
            txtPhone.Text = string.IsNullOrEmpty(_Person.Phone) ? "" : _Person.Phone;
            txtAddress.Text = string.IsNullOrEmpty(_Person.Address) ? "" : _Person.Address;

            if (_User.Gender == "Male")
                roMale.Checked = true;
            else if (_User.Gender == "Female")
                roFemale.Checked = true;

            txtUserName.Text = string.IsNullOrEmpty(_User.UserName) ? "" : _User.UserName;
            txtPassword.Text = string.IsNullOrEmpty(_User.Password) ? "" : _User.Password;

            LoadUserImage(string.IsNullOrEmpty(_User.ImagePath) ? "" : _User.ImagePath);
        }
        private int CalculatePermissions()
        {
            int permissionsValue = 0;

            if (chFull.Checked)
                permissionsValue = (int)clsBasnaUser.enPermissions.eAll;

            if (chZerw.Checked)
                permissionsValue = 0;

            if (chAddClient.Checked)
                permissionsValue |= (int)clsBasnaUser.enPermissions.pAddNewClient;
          
            if (chDeleteclient.Checked)
                permissionsValue |= (int)clsBasnaUser.enPermissions.pDeleteClient;

            if (chFindclient.Checked)
                permissionsValue |= (int)clsBasnaUser.enPermissions.pFindClient;

            if (chShowClient.Checked)
                permissionsValue |= (int)clsBasnaUser.enPermissions.pListClients;

            if (chCurrency.Checked)
                permissionsValue |= (int)clsBasnaUser.enPermissions.pCurrency;

            if (chLoginRegisters.Checked)
                permissionsValue |= (int)clsBasnaUser.enPermissions.pLoginRegister;

            if (chTransactions.Checked)
                permissionsValue |= (int)clsBasnaUser.enPermissions.pTranactions;

            if (chUsers.Checked)
                permissionsValue |= (int)clsBasnaUser.enPermissions.pManageUsers;

            return permissionsValue;
        }

        private void frmAddNewUser_Load(object sender, EventArgs e)
        {
            
            pnlHeader.BackColor = ColorTranslator.FromHtml("#002D72");
            txtFirstName.Click += textBox1_Click;
            txtLastName.Click += textBox1_Click;
            txtEmail.Click += textBox1_Click;
            txtAddress.Click += textBox1_Click;
            txtPhone.Click += textBox1_Click;
            txtUserName.Click += textBox1_Click;
            txtPassword.Click += textBox1_Click;
            txtFirstName.Text = "Enter First Name";
            txtFirstName.ForeColor = Color.Gray;

            _Lode();
        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            {
                _Person.FirstName = txtFirstName.Text;
                _Person.LastName = txtLastName.Text;
                _Person.Email = string.IsNullOrEmpty(txtEmail.Text) ? "" : txtEmail.Text;
                _Person.Phone = string.IsNullOrEmpty(txtPhone.Text) ? "" : txtPhone.Text;
                _Person.Address = string.IsNullOrEmpty(txtAddress.Text) ? "" : txtAddress.Text;

                _User.Gender = roMale.Checked ? "Male" : "Female";
                _User.UserName = txtUserName.Text;
                _User.Permissions = CalculatePermissions();
                _User.Password = txtPassword.Text;

                _User.ImagePath = string.IsNullOrEmpty(picEmage.ImageLocation) ? "" : picEmage.ImageLocation;

                if (_Person.Save())
                {
                    _User.PersonID = _Person.PersonID;

                    if (_User.Save())
                        MessageBox.Show("yes");
                    else
                        MessageBox.Show("No");
                }
                else
                {
                    MessageBox.Show("No nn");
                }
            }
            }

        private void lkSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                picEmage.ImageLocation = ofd.FileName;
                picEmage.Image = Image.FromFile(ofd.FileName);

                _User.ImagePath = ofd.FileName;
                lkRemove.Visible = true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFirstName.Text = "";
            txtLastName.Text   = "";
            txtEmail.Text   = "";
            txtPhone.Text   = "";
            txtAddress.Text = "";
            txtUserName.Text = "";
            txtPassword.Text = "";
        }

        private void lbTitle_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox1_Click(object sender, EventArgs e)
        {


            TextBox txt = sender as TextBox;
            if (txt != null && txt.ForeColor == Color.Gray)
            {
                txt.Text = "";
                txt.ForeColor = Color.Black;
            }


        }
    }
}
