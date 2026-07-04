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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace BankManagementSystem
{
    public partial class frmCurrency_Exchange: Form
    {
        string _CurrencyCode = "";
        clsBusinessLayer.clsBusinessCurrency Currency;
        clsBusinessLayer.clsBusinessCurrency Currency2;

        enum enMode { Empty = 0, Currencycode = 1 };
        enMode Mode;
        public frmCurrency_Exchange(string CurrencyCode)
        {
            InitializeComponent();

            this._CurrencyCode = CurrencyCode;

            if (CurrencyCode!="")
            {
                Mode = enMode.Currencycode;
            }else
                Mode = enMode.Empty;
        }

        private void frmCurrency_Exchange_Load(object sender, EventArgs e)
        {
            this.BackColor = ColorTranslator.FromHtml("#F5F7FA");
            pnlHeader.BackColor= ColorTranslator.FromHtml("#0B3D91");
            groupBox2.BackColor= Color.FromArgb(50, Color.LightGreen);
            txtCurrency1.Text = _CurrencyCode;
          //  gr.BackColor = Color.FromArgb(30, 8, 61, 145);
        }

        private void _Lode()
        {
            Currency = clsBusinessLayer.clsBusinessCurrency.FindCurrencyCode(txtCurrency1.Text.Trim());
            Currency2 = clsBusinessLayer.clsBusinessCurrency.FindCurrencyCode(txtCurrency2.Text.Trim());

            MessageBox.Show(

    $"From: {Currency.CurrencyCode()} Rate={Currency.Rate()}\n" +

    $"To: {Currency2.CurrencyCode()} Rate={Currency2.Rate()}");
           
            if (Currency != null && Currency2 != null)
            {
                float amount = (float)NumericUpDown.Value;

                float result = Currency.ConvertToOtherCurrency(amount, Currency2);

                label8.Text = $"{amount} {Currency.CurrencyCode()} = {result:F2} {Currency2.CurrencyCode()}";

                lblCountry.Text = Currency.Country();
                lblName.Text = Currency.CurrencyName();
                lblCode.Text = Currency.CurrencyCode();
                lblRate.Text = Currency.Rate().ToString();
            }
            }
      
        private void btnCancel_Click(object sender, EventArgs e)
        {
            _Lode();
        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
