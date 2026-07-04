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

namespace BankManagementSystem
{
    public partial class frmUpdateCurrencie: Form
    {
        enum enMode { Empty=0,Update=1};
        enMode Mode;
        string _currencyCode="";

        clsBusinessLayer.clsBusinessCurrency Currency;
        public frmUpdateCurrencie(string currencyCode)
        {
            InitializeComponent();
            this._currencyCode = currencyCode;
            if (this._currencyCode != "")
            {
                Mode = enMode.Update;
            }
            else
            {
                Mode = enMode.Empty;
                MessageBox.Show("Currency not found.");
                return;
            }
        }

        private void frmUpdateCurrencie_Load(object sender, EventArgs e)
        {
           
            this.BackColor = ColorTranslator.FromHtml("#F5F7FA");
            pnlHeader.BackColor = ColorTranslator.FromHtml("#0B3D91");
             _Lode();


        }
        private void _Lode()
        {
            Currency = clsBusinessLayer.clsBusinessCurrency.FindCurrencyCode(_currencyCode);

            if (Mode == enMode.Update)
            {
                lblCurrencyID.Text = Currency.CountryID().ToString();
                lblCountry.Text = Currency.Country();
                lblCurrencyCode.Text = Currency.CurrencyCode();
                lblCurrencyName.Text = Currency.CurrencyName();
                textBox1.Text = Currency.Rate().ToString();
            }

        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            Currency.UpdateRate(float.Parse(txtUpdateCurrencyRate.Text));
            if (Currency.Save())
            {
                MessageBox.Show("Currency updated successfully.");
            }

            else
            {
                MessageBox.Show("Currency not found.");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUpdateCurrencyRate.Text = "";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
