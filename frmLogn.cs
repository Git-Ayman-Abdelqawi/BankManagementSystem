using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataAccessLayer5;

using DataBusinessUser;
using clsCurrentUser;
using System.Web;
using System.Diagnostics.Eventing.Reader;
using System.Net;


namespace BankManagementSystem
{
    public partial class frmLogin: Form
    {
        int i = 3;
        public frmLogin()
        {
            InitializeComponent();
        }
     

        bool Loggedin = false;
        private void frmLogn_Load(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
            button1.BackColor = ColorTranslator.FromHtml("#3B82F6");

            pnlMain.BackColor = ColorTranslator.FromHtml("#3366CC  ");
            panel2.BackColor = ColorTranslator.FromHtml("#102D60    ");
            pnlRight.BackColor = ColorTranslator.FromHtml("#1A3B75     ");
           txtName.Text = "Enter your username";
            txtPassword.Text = "Enter your username";
        }
      
        private void _Perintg()
        {
            MessageBox.Show("Access Denied! Contact your Admin.\nPress any key to go back to Main Menu...");
        }
        private string _GetIPAddress()
        {
            string ipAddress = "";
            try
            {
                string hostName = Dns.GetHostName();
                IPAddress[] addresses = Dns.GetHostAddresses(hostName);

                
                foreach (IPAddress ip in addresses)
                {
                    if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    {
                        ipAddress = ip.ToString();
                        break;
                    }
                }
            }
            catch
            {
                ipAddress = "Unknown";
            }

            return ipAddress;
        }
        private void _Login(clsBasnaUser _Users, string Status)
        {
            clsBusinessLayer.clsBusinessDataLogin _Login = new clsBusinessLayer.clsBusinessDataLogin();

            if (_Users != null)
            {
                _Login.UserID = _Users.UserID;
                _Login.Permissions = _Users.Permissions.ToString();
            }
            else
            {
                _Login.UserID = 4;
                _Login.Permissions = "None";
            }

            _Login.Status = Status;
            _Login.LoginTime = DateTime.Now;
            _Login.IPAddress = _GetIPAddress();

            if (_Login.Save())
            {

            }
        }
        
        private void button2_Click(object sender, EventArgs e)
        {
            if (txtPassword.UseSystemPasswordChar)
                txtPassword.UseSystemPasswordChar = false;
            else
                txtPassword.UseSystemPasswordChar = true;

        }

      private void button1_Click(object sender, EventArgs e)
        {
            string reuslt = "Falluer";

            clsBasnaUser Find = clsBasnaUser.Find(txtName.Text, txtPassword.Text);

            if (Find != null)
            {
                if (Find.Permissions >= 0 || Find.CheckAccessPermission(clsBasnaUser.enPermissions.eAll))
                {
                    clsGlobal.CurrentUser = Find;
                    reuslt = "Success";
                    _Login(Find, reuslt);
                    Form frm = new frmMain();
                    frm.ShowDialog();


                    this.Close();
                    Loggedin = true;
                }
                else
                {
                  
                    _Perintg();
                  
                }
            }
            else
            {
                i--;
         
                MessageBox.Show($"Invalid Username/Password! You have {i} trials left.");
                txtName.Text = "";
                txtPassword.Text = "";
                _Login(null, reuslt);

                if (i ==0)
                {
                   
                    MessageBox.Show(
                        "Invalid Username/Password! You have 0 Trials to login.\nThe program will now close.",
                        "Login Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    Application.Exit(); // يغلق البرنامج نهائياً بعد 3 محاولات
                }
            }
        }

        private void txtName_Click(object sender, EventArgs e)
        {
            txtName.Text = "";
        }

        private void txtPassword_Click(object sender, EventArgs e)
        {
            txtPassword.Text = "";
        }
    }
}
