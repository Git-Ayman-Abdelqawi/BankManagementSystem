using DataAccessLayer5;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace BankManagementSystem
{
    public partial class frmAddEditClient: Form
    {
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;

        int _PersonID,_ClientID;
        clsBusinessLayer.clsBusinessPerson _Person;
        clsBusinessLayer.clsBasnaClient _Client;
        public frmAddEditClient(int PersonID,int ClientID)
        {
            InitializeComponent();
            _PersonID = PersonID;
            _ClientID = ClientID;
            if (_PersonID == -1 && ClientID == -1)

                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;
        }

        private void _LoadData()
        {
            if (_Mode == enMode.AddNew)
            {
                lbMode.Text = "Add New Client";
                _Person = new clsBusinessLayer.clsBusinessPerson();
                _Client = new clsBusinessLayer.clsBasnaClient();
                return;
            }

            _Person = clsBusinessLayer.clsBusinessPerson.FindPerson(_PersonID);
            _Client = clsBusinessLayer.clsBasnaClient.Find(_ClientID);

            if (_Person == null || _Client == null)
            {
                if (_Person != null)
                    MessageBox.Show("This person ID = " + _Person.PersonID);
                else
                    MessageBox.Show("Person not found");

                if (_Client != null)
                    MessageBox.Show("This client ID = " + _Client.ClientID);
                else
                    MessageBox.Show("Client not found");

                this.Close();
            }


            lbMode.Text = "Edit Person ID = " + _PersonID;
            txtFirstName.Text = _Person.FirstName;
            txtLastName.Text = _Person.LastName;
            txtEmail.Text = _Person.Email;
            txtPhone.Text = _Person.Phone;
            txtAddress.Text = _Person.Address;
            dtpDateOfBirth.Value = _Client.CreatedDate;
            txtAccount.Text = _Client.AccountNumber;
            txtBasnas.Text = _Client.Money.ToString();
            pictureBox1.ImageLocation = _Client.ImagePath;


        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _Person.FirstName = txtFirstName.Text;
            _Person.LastName = txtLastName.Text;
            _Person.Email = txtEmail.Text;
            _Person.Phone = txtPhone.Text;
            _Person.Address = txtAddress.Text;
            _Client.AccountNumber = txtAccount.Text;

            _Client.CreatedDate = dtpDateOfBirth.Value;
            _Client.Money =int.Parse(txtBasnas.Text);
            if (pictureBox1.ImageLocation != null)
                _Client.ImagePath = pictureBox1.ImageLocation;
            else
                _Client.ImagePath = null;

            if (_Person.Save())
            {
                _Client.PersonID = _Person.PersonID;
                lbMode.Text = "Edit Person ID = " + _Person.PersonID.ToString();
                if (_Client.Save())
                    MessageBox.Show("Data Saved Successfully.");
                else
                    MessageBox.Show("Error: Data Is not Saved Successfully.");

            }else
                MessageBox.Show("Error: Data Is not Saved Successfully.");


        }

        private void lkRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pictureBox1.ImageLocation = null;
            lkRemove.Visible = false;

        }

        private void lkSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.ImageLocation = ofd.FileName;   
                pictureBox1.Image = Image.FromFile(ofd.FileName);

                _Client.ImagePath = ofd.FileName;          
                lkRemove.Visible = true;                   
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void MainMenye_Load(object sender, EventArgs e)
        {
           this.BackColor= ColorTranslator.FromHtml("#EAF3FF");

            _LoadData();
        }

      
    }
}
