using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataAccessLayer5;
using clsCurrentUser;
using DataBusinessUser;
using System.Xml.Linq;
using System.IO;
using static DataAccessLayer5.clsBusinessLayer;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace BankManagementSystem
{

    public partial class frmMain : Form
    {
        clsBasnaUser Current = clsGlobal.CurrentUser;
        public frmMain()
        {
            InitializeComponent();
        }

        private void _RefreschContactsLast()
        {
            label6.Text = "Last Clients (" + clsBusinessLayer.clsBasnaClient.GetClientsCount() + ")Clients";
            textBox6.Text = clsBusinessLayer.clsBasnaClient.GetClientsTotalBalanceText();

            dgvAllContacts.DataSource = clsBusinessLayer.clsBasnaClient.GetAllClientsWithPersons();
            grTransactons.Visible = false;
            grClient.Visible = false;

            dgvAllContacts.RowTemplate.Height = 60;

            // إخفاء عمود المسار
            if (dgvAllContacts.Columns.Contains("ImagePath"))
                dgvAllContacts.Columns["ImagePath"].Visible = false;

            // إضافة عمود صورة في أول الجدول
            if (!dgvAllContacts.Columns.Contains("ClientImage"))
            {
                DataGridViewImageColumn imgCol = new DataGridViewImageColumn();
                imgCol.Name = "ClientImage";
                imgCol.HeaderText = "Image";
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                dgvAllContacts.Columns.Insert(0, imgCol);
            }

            // تعبئة الصور
            foreach (DataGridViewRow row in dgvAllContacts.Rows)
            {
                string path = row.Cells["ImagePath"].Value?.ToString();
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                    row.Cells["ClientImage"].Value = Image.FromFile(path);
                else
                    row.Cells["ClientImage"].Value = Properties.Resources.user;
            }

            // صورة شعار المستخدم الحالي
            if (!string.IsNullOrEmpty(Current.ImagePath) && File.Exists(Current.ImagePath))
            {
                PicLogo.Image = Image.FromFile(Current.ImagePath);
                lblDateUser.Text = DateTime.Now.ToShortDateString();
            }
            else
            {
                PicLogo.Image = Properties.Resources.Hiddin;
            }
        }



        private void Perintg()
        {
            MessageBox.Show("Access Denied! Contact your Admin.\nPress any key to go back to Main Menu...");
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            pnlSidebar.BackColor = ColorTranslator.FromHtml("#002D72");
            pnlBalance.BackColor = ColorTranslator.FromHtml("#002D72");
            //dgvAllContacts.RowHeadersWidth = 10;
            //groupBox1.BackColor = ColorTranslator.FromHtml("#002D72");
           

            _RefreschContactsLast();
        }
      
        private void btnUpdateClient_Click(object sender, EventArgs e)
        {
            if (Current.CheckAccessPermission(clsBasnaUser.enPermissions.pUpdateClients))
            {

                int personID = Convert.ToInt32(dgvAllContacts.CurrentRow.Cells["PersonID"].Value);
                int clientID = Convert.ToInt32(dgvAllContacts.CurrentRow.Cells["ClientID"].Value);

                Form frm = new frmAddEditClient(personID, clientID);
                frm.ShowDialog();

                _RefreschContactsLast();
                lblDashboard.Text = "Client Screen";

                grClient.Visible = true;
                grTransactons.Visible = false;

            }
            else
            {
                Perintg();
            }

        }
        private void button1_Click(object sender, EventArgs e)
        {


            if (Current.CheckAccessPermission(clsBasnaUser.enPermissions.pAddNewClient))
            {
                frmAddEditClient frm = new frmAddEditClient(-1, -1);
                frm.ShowDialog();
                dgvAllContacts.DataSource = clsBusinessLayer.clsBasnaClient.GetAllClientsWithPersons();
            }
            else
            {
                Perintg();
            }
        }
        private void btnFindClient_Click(object sender, EventArgs e)
        {
            if (txFind.Text=="")
            {
                MessageBox.Show("Account not found.");
                return;
            }
            DataTable Find = clsBusinessLayer.clsBasnaClient.GetClientWithPersonByAccount(txFind.Text);
            int i = 0;
            if (Current != null)
            {
                if (Current.CheckAccessPermission(clsBasnaUser.enPermissions.pFindClient))
                {
                    while (Find.Rows.Count != i)
                    {
                        MessageBox.Show("✅ Found successfully");
                        dgvAllContacts.DataSource = Find;
                        i++;



                    }
                    if (Find.Rows.Count == 0)
                    {
                        MessageBox.Show("Account not found.");
                        txFind.Text = "";
                    }
                } else
                {
                    Perintg();
                }
            }

        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (Current.CheckAccessPermission(clsBasnaUser.enPermissions.pshowClient))
            {
                _RefreschContactsLast();
                lblDashboard.Text = "Client Screen";

                grClient.Visible = true;
                grTransactons.Visible = false;
            }
            else
            {
                Perintg();
            }

        }
        private void btnClients_Click(object sender, EventArgs e)
        {
            label1.Text = "Last Clients (" + clsBusinessLayer.clsBasnaClient.GetClientsCount() + ")Clients";
            textBox3.Text = clsBusinessLayer.clsBasnaClient.GetClientsTotalBalanceText();

            clsBasnaUser Find = clsGlobal.CurrentUser;
            if (Find != null)
            {
                if (Find.CheckAccessPermission(clsBasnaUser.enPermissions.pListClients))
                {
                    clsGlobal.CurrentUser = Find;
                }
                else
                {
                    Perintg();

                }

            }
            else
            {
                MessageBox.Show("Access Denied! Contact your Admin.\nPress any key to go back to Main Menu...");

            }


            lblDashboard.Text = "Client Screen";
            grClient.Visible = true;
            grTransactons.Visible = false;




        }
        private void btnTransactions_Click(object sender, EventArgs e)
        {
            if (Current.CheckAccessPermission(clsBasnaUser.enPermissions.pTranactions))
            {
                lblDashboard.Text = "Deposit Screen";
                //   dgvAllContacts.DataSource= clsBusinessTransactions.GetAllTransactions();
                grTransactons.Visible = true;
                grClient.Visible = false;
            }
            else
            {
                Perintg();
            }
        }
        private void btnDeposit_Click(object sender, EventArgs e)
        {


            DataTable Find = clsBusinessLayer.clsBasnaClient.GetClientWithPersonByAccount(txDeposit.Text);

            int i = 0;
            while (Find.Rows.Count != i)
            {

                dgvAllContacts.DataSource = Find;
                i++;
                int clientID = Convert.ToInt32(Find.Rows[0]["ClientID"]);
                int personID = Convert.ToInt32(Find.Rows[0]["PersonID"]);

                Form frm = new frmDepositScreen(clientID, personID, -1);
                frm.ShowDialog();
                DataTable Find2 = clsBusinessLayer.clsBasnaClient.GetClientWithPersonByAccount(txDeposit.Text);

                dgvAllContacts.DataSource = Find2;





            }
            if (Find.Rows.Count == 0)
            {
                MessageBox.Show("Account not found.");
                txDeposit.Text = "";
            }

            lblDashboard.Text = "Deposit Screen";
            //   dgvAllContacts.DataSource= clsBusinessTransactions.GetAllTransactions();
            grTransactons.Visible = true;
            grClient.Visible = false;

        }
        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            DataTable Find = clsBusinessLayer.clsBasnaClient.GetClientWithPersonByAccount(txDeposit.Text);
            int i = 0;
            int x = 0;
            while (Find.Rows.Count != i)
            {

                dgvAllContacts.DataSource = Find;
                i++;
                int clientID = Convert.ToInt32(Find.Rows[0]["ClientID"]);
                int personID = Convert.ToInt32(Find.Rows[0]["PersonID"]);
                x = clientID;
                Form frm = new frmDepositScreen(clientID, personID, 1);
                frm.ShowDialog();

                DataTable Find2 = clsBusinessLayer.clsBasnaClient.GetClientWithPersonByAccount(txDeposit.Text);
                dgvAllContacts.DataSource = Find2;




            }
            if (Find.Rows.Count == 0)
            {
                MessageBox.Show("Account not found.");
                txDeposit.Text = "";
            }

            lblDashboard.Text = "Deposit Screen";
            // dgvAllContacts.DataSource= clsBusinessTransactions.GetTransactionsByClientID(x);
            grTransactons.Visible = true;
            grClient.Visible = false;

        }
        private void btnTotalBalances_Click(object sender, EventArgs e)
        {
            DataTable Find = clsBusinessLayer.clsBasnaClient.GetClientWithPersonByAccount(txDeposit.Text);
           
            int i = 0;
            int x = 0;
            while (Find.Rows.Count != i)
            {

                dgvAllContacts.DataSource = Find;
                i++;
                int clientID = Convert.ToInt32(Find.Rows[0]["ClientID"]);
                int personID = Convert.ToInt32(Find.Rows[0]["PersonID"]);
                string AccountNumber = (Find.Rows[0]["AccountNumber"].ToString());
                x = clientID;
                Form frm = new frmTransfer(AccountNumber);
                frm.ShowDialog();
                





            }
            if (Find.Rows.Count == 0)
            {
                MessageBox.Show("Account not found.");
                txDeposit.Text = "";
            }

            lblDashboard.Text = "Deposit Screen";
            grTransactons.Visible = true;
            grClient.Visible = false;

        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            clsGlobal._Logout();

            this.Hide();
            frmLogin frm = new frmLogin();
            frm.ShowDialog();

            this.Close();
        }
        private void btnDeleteClient_Click(object sender, EventArgs e)
        {
            if (Current != null && Current.CheckAccessPermission(clsBasnaUser.enPermissions.pDeleteClient))
            {
                string account = txFind.Text.Trim().ToUpper();
                DataTable Find = clsBusinessLayer.clsBasnaClient.GetClientWithPersonByAccount(account);

                if (Find.Rows.Count > 0)
                {
                    int personID = Convert.ToInt32(Find.Rows[0]["PersonID"]);
                    int clientID = Convert.ToInt32(Find.Rows[0]["ClientID"]);

                    if (clsBusinessLayer.clsBasnaClient.DeleteClient(clientID, personID))
                    {
                        MessageBox.Show("Client deleted successfully.");
                        _RefreschContactsLast();
                    }
                    else
                    {
                        MessageBox.Show("Deletion failed.");
                    }

                }
                else
                {
                    MessageBox.Show("Access Denied! Contact your Admin.");
                }

                lblDashboard.Text = "Client Screen";
                grClient.Visible = true;
                grTransactons.Visible = false;
            }
        }
        private void btnLoginRegisters_Click(object sender, EventArgs e)
        {
            if (Current != null && Current.CheckAccessPermission(clsBasnaUser.enPermissions.pLoginRegister))
            {
                dgvAllContacts.DataSource = clsBusinessLayer.clsBusinessDataLogin.GetAllLoginandUsers();
            }
            else
            {
                Perintg();
            }
            }
        private void txDeposit_TextChanged(object sender, EventArgs e)
        {
            DataTable result = clsBusinessLayer.clsBasnaClient.SearchClientsByName(txDeposit.Text);

            if (result.Rows.Count > 0)
            {
                dgvAllContacts.DataSource = result;
            }
            else
            {
                dgvAllContacts.DataSource = null;
            }
        }
        private void btnCurrency_Click(object sender, EventArgs e)
        {
            if (Current != null && Current.CheckAccessPermission(clsBasnaUser.enPermissions.pCurrency))
            {
                Form frm = new frmCurrencyExchange();
                frm.ShowDialog();
            }
            else
            {
                Perintg();
            }
           
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            if (Current.CheckAccessPermission(clsBasnaUser.enPermissions.pManageUsers))
            {

                Form fr = new frmUser();
                fr.ShowDialog();
            }
            else
            {
                Perintg();
            }
        }

        private void dgvAllContacts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
