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
    public partial class UpdateForm : Form
    {
        int uid;
        double GoalCalorie;
        string uname;
        public UpdateForm(int uid,string uname)
        {
            InitializeComponent();
            this.uid = uid;
           this.uname = uname;
        }

        private void UpdateForm_Load(object sender, EventArgs e)
        {
            lblUserName.Text ="User Name=" +this.uname;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            UserinfoClass userupdate = new UserinfoClass();

            if (txtPassword.Text == "" && txtGoalCalorie.Text == "")
            {
                MessageBox.Show("Please Enter Your Data.", "Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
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

            try
            {

                GoalCalorie = double.Parse(txtGoalCalorie.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("Target Calorie must be the Number.", "Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }

            if (GoalCalorie < 300 | GoalCalorie >= 10000)
            {

                MessageBox.Show("Target Calorie must between 300 and 10000.", "Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }
            bool status = userupdate.UpdateUser(uid,uname,txtPassword.Text, double.Parse(txtGoalCalorie.Text));
            if (status)
            {
                MessageBox.Show("Updated Success User Infomation. User Name=" +uname.ToString(), "Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Update Error", "Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
            }
        }

        private void txtGoalCalorie_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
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

        private void lblUserID_Click(object sender, EventArgs e)
        {

        }

        private void btnquit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

     

        private void btnclear_Click_1(object sender, EventArgs e)
        {
            txtPassword.Text = "";
            txtGoalCalorie.Text = "";
            txtPassword.Focus();
        }
    }
}
