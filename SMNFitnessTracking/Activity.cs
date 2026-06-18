using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace SMNFitnessTracking
{
    public partial class Activity : Form
    {
        int userId;
        int aid;
        float time;
        float weight;
        float MET;
        string uname;
        public Activity(int uid, string uname)
        {
            InitializeComponent();
            this.userId = uid;
            this.uname=uname;
        }

        private void Activity_Load(object sender, EventArgs e)
        {
            timer1.Start();
            lblUserName.Text ="Welcome User Name=" +this.uname;

            ActivityClass fc = new ActivityClass();
            lblGoal.Text = "Goal Calorie=" + fc.GetGoalCalorie(this.userId).ToString();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblMetric3_Click(object sender, EventArgs e)
        {

        }

        private void rdoWalking_CheckedChanged(object sender, EventArgs e)
        {
            aid = 1;
            var choices = new Dictionary<string, string>();
            choices[""] = "none";
            choices["2.0"] = "Slow= 2.0";
            choices["3.3"] = "Normal = 3.3";
            choices["5.0"] = "Powerful=5.0";
            cboMetric3.DataSource = new BindingSource(choices, null);
            cboMetric3.DisplayMember = "Value";
            cboMetric3.ValueMember = "Key";
            lblactivity.Text = "Walking";
            pbimage.ImageLocation = Application.StartupPath + "\\image\\walking.jpg";
        }

        private void rdoSwimming_CheckedChanged(object sender, EventArgs e)
        {
            aid = 2;
            var choices = new Dictionary<string, string>();
            choices[""] = "none";
            choices["6.0"] = "Recreational Slow = 6.0";
            choices["8.0"] = "Moderate pace = 8.0";
            choices["9.8"] = "Vigorous pace = 9.8";
            cboMetric3.DataSource = new BindingSource(choices, null);
            cboMetric3.DisplayMember = "Value";
            cboMetric3.ValueMember = "Key";
            lblactivity.Text = "Swimming";
            pbimage.ImageLocation = Application.StartupPath + "\\image\\swimming.jpg";
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (txtMetric1.Text == "" && txtMertric2.Text == "" && cboMetric3.SelectedValue.ToString() == "")
            {
                MessageBox.Show("Please Enter Your Data.", "Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }

            try {
               weight = float.Parse(txtMetric1.Text);
            }
            catch(Exception) {
                MessageBox.Show("Weight must be the Number and Kg.", "Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }
            if (weight<50 | weight>=150) {

                MessageBox.Show("Weight must between 50 and 150 Kg.", "Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;

            }


            try {
               time= float.Parse(txtMertric2.Text);
            }
            catch (Exception) {
                MessageBox.Show("Time must be the Number.", "Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }


            if (time<0.3 | time>=0.8)
            {

                MessageBox.Show("Time must between 0.3 and 0.8 hours.", "Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }

            try {
               MET= float.Parse(cboMetric3.SelectedValue.ToString());
            }
            catch (Exception) {
                MessageBox.Show("MET must not be the none.", "Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }
            
            float toDaycalorie = time * weight * MET;
            MessageBox.Show("Calorie burnting is Success.", "Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            lblTodayCalorie.Text = "Today Burnting Calorie=" + toDaycalorie.ToString();

            ActivityClass fc = new ActivityClass();
            fc.InsertMetric(this.userId, aid, toDaycalorie, DateTime.Now);

            double totalCalorie;
            totalCalorie = fc.GetTotalCalorie(this.userId);
            lblTotalCalorie.Text = "Total Calorie=" + totalCalorie.ToString();

            double goalCalorie;
            goalCalorie = fc.GetGoalCalorie(this.userId);

            double remain = goalCalorie - totalCalorie;
            groupBox3.Visible = true;
            btnload.Visible = true;
            btnquit.Visible = true;
            if (remain <= 0)
            {
                lblStatus.Visible = false; 
                MessageBox.Show("Bravo 👏👏!You reach Your Goal and Success.", "Notifications", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            }
            else

            { lblStatus.Text = remain.ToString() + " Remaining Calorie";
            }


        }

        private void rdoyoga_CheckedChanged(object sender, EventArgs e)
        {
            aid = 3;
            var choices = new Dictionary<string, string>();
            choices[""] = "none";
            choices["2.0"] = "Restorative Yoga = 2.0";
            choices["3.0"] = "Kundalini Yoga = 3.0";
            choices["4.0"] = "Power Yoga = 4.0";
            cboMetric3.DataSource = new BindingSource(choices, null);
            cboMetric3.DisplayMember = "Value";
            cboMetric3.ValueMember = "Key";
            lblactivity.Text = "Yoga";
            pbimage.ImageLocation = Application.StartupPath + "\\image\\yoga.jpg";
        }

        private void rdcycling_CheckedChanged(object sender, EventArgs e)
        {
            aid = 4;
            var choices = new Dictionary<string, string>();
            choices[""] = "none";
            choices["4.0"] = "Leisure cycling= 4.0";
            choices["6.8"] = "Moderate pace  = 6.8";
            choices["10.0"] = "Vigorous = 10.0";
            cboMetric3.DataSource = new BindingSource(choices, null);
            cboMetric3.DisplayMember = "Value";
            cboMetric3.ValueMember = "Key";
            lblactivity.Text = "Cycling";
            pbimage.ImageLocation = Application.StartupPath + "\\image\\cycling.jpg";
        }

        private void rdoelliptical_CheckedChanged(object sender, EventArgs e)
        {
            aid = 5;
            var choices = new Dictionary<string, string>();
            choices[""] = "none";
            choices["4.6"] = " light = 4.6";
            choices["5.0"] = "moderate = 5.0";
            choices["5.8"] = "vigorous = 5.8";
            cboMetric3.DataSource = new BindingSource(choices, null);
            cboMetric3.DisplayMember = "Value";
            cboMetric3.ValueMember = "Key";
            lblactivity.Text = "Elliptical Exercises";
            pbimage.ImageLocation = Application.StartupPath + "\\image\\elliptical.jpg";
        }

        private void rdojogging_CheckedChanged(object sender, EventArgs e)
        {
            aid = 6;
            var choices = new Dictionary<string, string>();
            choices[""] = "none";
            choices["7.0"] = "Easy jog = 7.0";
            choices["8.3"] = "Light jog = 8.3";
            choices["9.8"] = "Steady jog = 9.8";
            cboMetric3.DataSource = new BindingSource(choices, null);
            cboMetric3.DisplayMember = "Value";
            cboMetric3.ValueMember = "Key";
            lblactivity.Text = "Jogging";
            pbimage.ImageLocation = Application.StartupPath + "\\image\\jogging.jpg";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbldate.Text = DateTime.Now.ToLongDateString();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }

        private void btnload_Click(object sender, EventArgs e)
        {
            ActivitiesTable activities = new ActivitiesTable(userId,uname);
            activities.ShowDialog();
        }

        private void btnquit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {
            
        }

        private void lblUserName_Click(object sender, EventArgs e)
        {

        }
    }
}
