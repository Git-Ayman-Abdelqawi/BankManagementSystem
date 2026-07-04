using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using clsCurrentUser;
using DataAccessLayer5;
namespace BankManagementSystem
{
    public partial class frmTransfer: Form
    {
        clsBusinessLayer.clsBasnaClient FromClient;

        clsBusinessLayer.clsBasnaClient ToClient = new
             clsBusinessLayer.clsBasnaClient();

       
        public frmTransfer(string AccountNumber)
        {
            InitializeComponent();
           
            this.FromClient = clsBusinessLayer.clsBasnaClient.FindByAccount(AccountNumber);
            
           
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ToClient = clsBusinessLayer.clsBasnaClient.FindByAccount(txtSearsh.Text);

            if (ToClient != null)
            {
                lblTFullName.Text = ToClient.FirstName + " " + ToClient.LastName;
                lblTFCurrentBalance.Text = ToClient.Money.ToString();
                lblTFAccountNumber.Text = ToClient.AccountNumber;
            }
            else
            {
                lblTFullName.Text = "";
                lblTFCurrentBalance.Text = "";
                lblTFAccountNumber.Text = "";

                MessageBox.Show(
                    "The account number you entered does not exist.\nPlease enter a valid account number.",
                    "Account Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void frmTransfer_Load_1(object sender, EventArgs e)
        {
            dataGridView1.DataSource = clsBusinessLayer.clsBusinessTransfers.GetAllLTransfers();
            if (FromClient != null)
            {
                lblFullName.Text = FromClient.FirstName + " " + FromClient.LastName;
                lblCurrentBalance.Text = FromClient.Money.ToString();
                lblAccountNumber.Text = FromClient.AccountNumber;
            }
            else
            {
                lblFullName.Text = "";
                lblCurrentBalance.Text = "";
                lblAccountNumber.Text = "";

                MessageBox.Show(
                    "The account number you entered does not exist.\nPlease enter a valid account number.",
                    "Account Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

      

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            decimal amount = decimal.Parse(txtFromAccount.Text);


            if (lblTFAccountNumber.Text == "?" && lblTFCurrentBalance.Text == "?")
            {
                MessageBox.Show(
                    "Error: No recipient account selected.\nPlease search and select a valid account before proceeding.",
                    "Recipient Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to transfer {amount}?",
                "Confirm Transfer",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                clsBusinessLayer.clsBusinessTransactions transaction
                    = new clsBusinessLayer.clsBusinessTransactions();

                if (amount <= FromClient.Money)
                {
                    if (transaction.Withdraw(amount, FromClient.ClientID, FromClient.Money))
                    {
                      
                        FromClient.Money -= (int)amount;
                        lblCurrentBalance.Text = FromClient.Money.ToString();

                       
                        if (transaction.Deposit(ToClient.ClientID, amount))
                        {
                            ToClient.Money += (int)amount;
                            txtBalanceAfter.Text = ToClient.Money.ToString();


                            transaction.ClientID = FromClient.ClientID;
                            transaction.TransactionType = "Transfer";
                            transaction.Amount = amount;
                            transaction.TransactionDate = DateTime.Now;
                            transaction.Notes = txtNotes.Text;

                            if (transaction.Save())
                            {
                                clsBusinessLayer.clsBusinessTransfers transfer = new clsBusinessLayer.clsBusinessTransfers();

                                transfer.TransactionID = transaction.TransactionID;
                                transfer.FromClientID = FromClient.ClientID;
                                transfer.ToClientID = ToClient.ClientID;
                                transfer.Amount = amount;
                                transfer.TransferDate = DateTime.Now;
                                transfer.Notes = txtNotes.Text;
                                transfer.UserID = clsGlobal.CurrentUser.UserID;

                                if (transfer.Save())
                                {
                                    MessageBox.Show(
                                        $"Transfer successful!\nAmount: {amount}",
                                        "Transaction Completed",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information
                                    );
                                    label4.Text = txtFromAccount.Text;
                                    dataGridView1.DataSource = clsBusinessLayer.clsBusinessTransfers.GetAllLTransfers();
                                   
                                }
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Error: Transaction could not be saved in Transactions table.",
                                    "Transaction Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error
                                );
                            }
                        }
                        else
                        {
                            MessageBox.Show(
                                "Error: Deposit failed. Please try again.",
                                "Transaction Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                            );
                        }
                    }
                    else
                    {
                        MessageBox.Show(
                            "Error: Withdrawal failed. Please try again.",
                            "Transaction Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
                else
                {
                    MessageBox.Show(
                        "Error: The transfer amount exceeds the available balance.",
                        "Insufficient Funds",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            else
            {
                MessageBox.Show(
                    "Transfer cancelled by user.",
                    "Cancelled",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
