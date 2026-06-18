using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace SMNFitnessTracking
{
    public partial class ActivitiesTable : Form
    {
        int userId;
        string uname;
        public ActivitiesTable(int uid, string uname)
        {
            InitializeComponent();
            this.userId = uid;
            this.uname = uname;
        }

        private void ActivitiesTable_Load(object sender, EventArgs e)
        {
            ActivityClass ac = new ActivityClass();
            lblUserName.Text = "Welcome User Name=" +this.uname;
        }

        private void btnload_Click(object sender, EventArgs e)
        {
            ActivityClass ac = new ActivityClass();
            DataTable dt = ac. ShowUserActvities(userId,uname);
            dgwtable.DataSource = dt;
            dgwtable.Visible= true;
            txttable.Visible = true;
            this.uname = dt.TableName;
        }

        private void lblUserID_Click(object sender, EventArgs e)
        {

        }

        private void dgwtable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnquit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
