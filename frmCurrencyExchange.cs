using clsCurrentUser;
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
using System.Xml.Linq;
using System.IO;
namespace BankManagementSystem
{
    public partial class frmCurrencyExchange: Form
    {
        public frmCurrencyExchange()
        {
            InitializeComponent();
        }

        private void frmCurrencyExchange_Load(object sender, EventArgs e)
        {
            lblUser.Text = clsGlobal.CurrentUser.UserName;
            lblDate.Text = clsGlobal.CurrentUser.CreatedDate.ToString();
            if (!string.IsNullOrEmpty(clsGlobal.CurrentUser.ImagePath) && File.Exists(clsGlobal.CurrentUser.ImagePath))
            {
                pictureBox1.Image = Image.FromFile(clsGlobal.CurrentUser.ImagePath);
               
            }
            else
            {
                // صورة افتراضية إذا ما في صورة محفوظة
                pictureBox1.Image = Properties.Resources.Hiddin;
            }
            pnlHeader.BackColor = ColorTranslator.FromHtml("#0B3D91");
            pnlMenu.BackColor = ColorTranslator.FromHtml("#F8FAFC");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            dgvAllContacts.DataSource =
           clsBusinessLayer.clsBusinessCurrency.GetallCurrencies();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            DataTable Find = clsBusinessLayer.clsBusinessCurrency.SearchCurrenciesByCode(txtSearch.Text);

            if (cbFind.SelectedIndex==0 && Find.Rows.Count > 0)
            {
              
                dgvAllContacts.DataSource = Find;
            }
            else if(cbFind.SelectedIndex == 1 && Find.Rows.Count > 0)
            {
               

                dgvAllContacts.DataSource = Find;
            }
        }

        private void btnUpdateRate_Click(object sender, EventArgs e)
        {
            string CurrencyCode = (dgvAllContacts.CurrentRow.Cells["CurrencyCode"].Value).ToString();
            DataTable Find = clsBusinessLayer.clsBusinessCurrency.SearchCurrenciesByCode(txtSearch.Text);

            if (Find ==null)
            {
                MessageBox.Show("No search");
                return;
            }
            if (Find == null || Find.Rows.Count == 0)
            {
                MessageBox.Show("No search results found.");
                return;
            }else
            {
                Form frm = new frmUpdateCurrencie(CurrencyCode);
                frm.ShowDialog();
            }
            

        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCurrencyCala_Click(object sender, EventArgs e)
        {
            string CurrencyCode = (dgvAllContacts.CurrentRow.Cells["CurrencyCode"].Value).ToString();
            if (CurrencyCode !=null)
            {
                Form frm = new frmCurrency_Exchange(CurrencyCode);
                frm.ShowDialog();
               
            }
            else
            {
                MessageBox.Show("No search results found.");
                return;
            }
        }
    }
}
