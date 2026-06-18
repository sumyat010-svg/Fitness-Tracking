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
    public partial class Registration : Form
    {
        double GoalCalorie;
        int uid;
        string uname;
     
        public Registration()
        {
            InitializeComponent();
           
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {

            UserinfoClass user = new UserinfoClass();

            if (txtUsername.Text == "" && txtPassword.Text == "" && txtGoalCalorie.Text == "")
            {
                MessageBox.Show("Please Enter Your Data.", "Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                return;
            }

            Regex regCapletter = new Regex("[A-Z]");
            Regex regSmallletter = new Regex("[a-z]");
            Regex regNumber = new Regex("[0-9]");
            if (!regCapletter.IsMatch(txtUsername.Text) | !regSmallletter.IsMatch(txtUsername.Text) | !regNumber.IsMatch(txtUsername.Text) | txtUsername.Text.Length > 12)
            {

                MessageBox.Show("User name must contain Capital,Small Letter,Number and 12 characters at Most..", "Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }


            Regex regCap = new Regex("[A-Z]");
            Regex regSmall = new Regex("[a-z]");
            Regex regNum= new Regex("[0-9]");

            if (!regCap.IsMatch(txtPassword.Text) | !regSmall.IsMatch(txtPassword.Text) | !regNum.IsMatch(txtPassword.Text)|
                txtPassword.Text.Length != 12)
            {
                MessageBox.Show("Password must contain 12 characters and One Capital and One Small letter and Number.", "Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }
        
            try {

                GoalCalorie = double.Parse(txtGoalCalorie.Text);
            }
            catch(Exception) {
                MessageBox.Show("Target Calorie must be the Number.", "Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }

            if (GoalCalorie < 300 | GoalCalorie >= 10000) {
                
                MessageBox.Show("Target Calorie must between 300 and 10000.", "Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return ;
            }

            user.Uname = txtUsername.Text;
            this.uname = txtUsername.Text;
            user.Upassword = txtPassword.Text;
            user.GoalCal = double.Parse(txtGoalCalorie.Text);

            if(user.CheckExisitingUser(user.Uname) !=0)
            {
                MessageBox.Show("User already Registration.","Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }

            uid = user.Registration(user.Uname);

            if (uid != 0)
            {
                MessageBox.Show("Registration Success. User Name=" +uname.ToString(),"Notifications",MessageBoxButtons.OKCancel,MessageBoxIcon.Information);
                Activity activity = new Activity(uid,uname);
                activity.ShowDialog();

            }

            else
            {
                MessageBox.Show("Registration Failed", "Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
          
            }
            }

   

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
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

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.ShowDialog();
        }

        private void btnquit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Registration_Load(object sender, EventArgs e)
        {

        }

 

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnclear_Click_1(object sender, EventArgs e)
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtGoalCalorie.Text = "";
            txtUsername.Focus();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
