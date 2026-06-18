using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SMNFitnessTracking
{
    public partial class Login : Form
    {
        int uid;
        int loginattempts;
        Timer lockTimer = new Timer();
        int countdown;
        string uname;
        public Login()
        {
            InitializeComponent();
             
         
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
        

            if (txtUsername.Text == "" && txtPassword.Text == "")
            {
                MessageBox.Show("Please Enter Your Data.", "Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                return;
            }

            Regex regCapletter = new Regex("[A-Z]");
            Regex regSmallletter = new Regex("[a-z]");
            Regex regNumber = new Regex("[0-9]");

            if (!regCapletter.IsMatch(txtUsername.Text) | !regSmallletter.IsMatch(txtUsername.Text) | !regNumber.IsMatch(txtUsername.Text) | txtUsername.Text.Length > 12)
            {

                MessageBox.Show("User name must contain Capital,Small Letter,Number and 12 characters at Most.", "Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }
       
            Regex regCap = new Regex("[A-Z]");
            Regex regSmall = new Regex("[a-z]");
            Regex regNum = new Regex("[0-9]");

            if (!regCap.IsMatch(txtPassword.Text) | !regSmall.IsMatch(txtPassword.Text) | !regNum.IsMatch(txtPassword.Text) |
                txtPassword.Text.Length != 12)
            {
                MessageBox.Show("Password must contain 12 characters and One Capital and One Small letter and Number.", "Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }
            UserinfoClass userlogin = new UserinfoClass();
            userlogin.Uname = txtUsername.Text;
            this.uname= txtUsername.Text;
            userlogin.Upassword = txtPassword.Text;

            uid = userlogin.Login(userlogin.Uname);
            if (uid != 0)
            {
                MessageBox.Show("Login success. User Name=" +uname.ToString(),"Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                Activity activity = new Activity(uid, uname);
                activity.ShowDialog();

                loginattempts = 0;
                btnLogin.Text = "Login";
                btnLogin.Enabled = true;
                btnUpdate.Enabled = true;
               
            }

            else 
            {
                loginattempts++;
                if (loginattempts >= 3)
                {
                    MessageBox.Show("Login failed 3 Times. Lock the Login.", "Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                   
                    btnLogin.Enabled = false;
                    countdown = 60;
                    lockTimer.Interval = 1000;
                    lockTimer.Tick += timer1_Tick;
                    lockTimer.Start();
                   btnLogin.Text=$"Login ({countdown})";
                }
                else
                {
                    MessageBox.Show($"Login failed. Failed {loginattempts} of 3.", "Notifications", MessageBoxButtons.OKCancel,MessageBoxIcon.Error);
                }
            }

           
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
           UpdateForm UpdateUser = new UpdateForm(uid,uname);
            UpdateUser.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void chkPassword_CheckedChanged(object sender, EventArgs e)

        {

            if (chkPassword.Checked)
            {
                txtPassword.PasswordChar = '\0';
            }

            else
            {
                txtPassword.PasswordChar = '*';

            }


        }

        private void btnquit_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtUsername.Focus();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            countdown--;

            if (countdown > 0)
            {
                btnLogin.Text = $"Login ({countdown})";
            }
            else
            {
                lockTimer.Stop();
                lockTimer.Tick -= timer1_Tick;

                btnLogin.Enabled = true;
                btnLogin.Text = "Login";
                loginattempts = 0; 
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
