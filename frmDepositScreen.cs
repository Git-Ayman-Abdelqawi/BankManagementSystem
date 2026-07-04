
using DataAccessLayer5;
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
namespace BankManagementSystem
{
    public partial class frmDepositScreen : Form
    {
        public enum enMode { Deposit = 0, Withdraw = 1 };
        private enMode _Mode;

        int _PersonID, _ClientID,Number;
        clsBusinessLayer.clsBusinessPerson _Person;
       clsBusinessLayer.clsBasnaClient _Client;
      clsBusinessLayer. clsBusinessTransactions _Transaction;
        public frmDepositScreen(int ClientID,int PersonID,int Num)
        {
            InitializeComponent();
            _PersonID = PersonID;
            _ClientID = ClientID;
            Number = Num;
            if (_PersonID !=-1 && _ClientID != -1 && Num==-1)

                _Mode = enMode.Deposit;
            else
                _Mode = enMode.Withdraw;
        }
        private void _LoadData()
        {
            _Person = clsBusinessLayer.clsBusinessPerson.FindPerson(_PersonID);
            _Client = clsBusinessLayer.clsBasnaClient.Find(_ClientID);


            dataGridView1.BackgroundColor = Color.LightBlue;
            dataGridView1.DataSource = clsBusinessLayer.clsBusinessTransactions.GetAllTransactions();
            if (_Mode == enMode.Deposit)
            {
                lblDeposit.Text = "Deposit Secreen ";
                cbTransactionType.SelectedIndex = 0;
                lbModeTr.Text = "Edit Client ID = " + _ClientID;
                txtFirstName.Text = _Person.FirstName;
                txtLastName.Text = _Person.LastName;
                textBox1.Text = _Person.Email;
                txtPhone2.Text = _Person.Phone;
                txtAccount.Text = _Client.AccountNumber;
                txtBasnas.Text = _Client.Money.ToString();
                pictureBox1.ImageLocation = _Client.ImagePath;

                return;
            }

          

            if (_Person == null && _Client == null)
            {
                MessageBox.Show("This form will be closed because No Person with ID = " + _PersonID);
                this.Close();

                return;
            }
            lblDeposit.Text = "Withdraw Secreen ";
            cbTransactionType.SelectedIndex = 1;
            lbModeTr.Text = "Edit Client ID = " + _ClientID;
            txtFirstName.Text = _Person.FirstName;
            txtLastName.Text = _Person.LastName;
            textBox1.Text = _Person.Email;
            txtPhone2.Text = _Person.Phone;
            txtAccount.Text = _Client.AccountNumber;
            txtBasnas.Text = _Client.Money.ToString();
            pictureBox1.ImageLocation = _Client.ImagePath;
            label5.Text = "Withdraw";

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _Transaction = new clsBusinessLayer.clsBusinessTransactions();
            _Transaction.Amount = decimal.Parse(txAmount.Text);
            _Transaction.ClientID = _Client.ClientID;
            _Transaction.Notes = txNotes.Text;
            _Transaction.TransactionDate = dtTransactionDate.Value;
            _Transaction.TransactionType = cbTransactionType.SelectedItem.ToString();

            DialogResult result = MessageBox.Show(
      $"Do you want to proceed with {_Mode}?\nAmount: {_Transaction.Amount}",
      "Transaction Confirmation",
      MessageBoxButtons.OKCancel,
      MessageBoxIcon.Question
  );

            if (result == DialogResult.OK)
            {
                if (_Mode == enMode.Deposit)
                    _Transaction.Deposit(_ClientID, _Transaction.Amount);
                else

                  if (_Transaction.Withdraw(_Transaction.Amount, _ClientID,  _Client.Money))
                {
                    
                }
                else
                {
                    MessageBox.Show(
                        "Error: The withdrawal amount exceeds the available balance.",
                        "Insufficient Funds",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                if (_Transaction.Save())
                {
                    MessageBox.Show($"{_Mode} Done Successfully\nAmount: {_Transaction.Amount}",
                                    "Transaction Completed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                    dataGridView1.DataSource = clsBusinessLayer.clsBusinessTransactions.GetTransactionsByClientID(_ClientID);
                }
                else
                {
                    MessageBox.Show("Error: Data Is not Saved Successfully.",
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Operation Cancelled.",
                                "Cancelled",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnConsale_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmDepositScreen_Load(object sender, EventArgs e)
        {
           



                btnConsale.BackColor = Color.Orange;
            btnSave.BackColor = Color.Blue;
            _LoadData();
        }
    }
}
