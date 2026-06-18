using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace SMNFitnessTracking
{
    internal class UserinfoClass
    {
        private string uid;
        private string uname;
        private string upassword;
        private double goalCal;

        OleDbCommand cmd;
        OleDbConnection con;
        string conStr;
        public UserinfoClass()
        {
            conStr = "Provider=Microsoft.ACE.OLEDB.12.0;" +
             "Data Source=" + Application.StartupPath + @"\Database1.mdb";

            con = new OleDbConnection(); //create connection object
            con.ConnectionString = conStr;
            con.Open();
            cmd = new OleDbCommand();
            cmd.Connection = con;
        }

        public string Uid
        { get { return uid; } set { uid = value; } }
        public string Uname
        {
            get { return uname; }
            set { uname = value; }
        }
        public string Upassword
        {
            get { return upassword; }
            set { upassword = value; }
        }
        public double GoalCal { get { return goalCal; } set { goalCal = value; } }

        public int CheckExisitingUser(string userName)
        {
            int id = 0;
            string query = "SELECT userId FROM [tblUser] WHERE userName = ?";
            cmd.CommandText = query;
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("?", userName);

            OleDbDataReader reader = null;

            try
            {
                reader = cmd.ExecuteReader();
                if (reader != null && reader.Read())
                {
                    if (!reader.IsDBNull(0))
                        id = reader.GetInt32(0);
                }
            }
            catch (OleDbException oex)
            {
                string msg = oex.Message;
            }
            finally
            {
                reader.Close();
                con.Close();
            }

            return id;




        }

        public int Registration(string uname)
        {
            int id = 0;
           

            try
            {

                con.Open();
                cmd.Parameters.Clear();
                cmd.CommandText = "INSERT INTO [tblUser] ([userName], [password], [goalCalorie]) VALUES (?, ?, ?)";
                cmd.Parameters.AddWithValue("?", this.uname);
                cmd.Parameters.AddWithValue("?", this.upassword);
                cmd.Parameters.AddWithValue("?", this.goalCal);
                cmd.ExecuteNonQuery();
                id = CheckExisitingUser(this.uname);


            }
            catch (OleDbException oex)
            {
                string msg = oex.Message;
              
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }

            return id;

        }
        public int Login(string uname)
        {
            int id = 0;

            try
            {


               string loginquery  = @"
                    SELECT userId 
                    FROM [tblUser] 
                    WHERE StrComp(userName, ?, 0) = 0 
                    AND StrComp(password, ?, 0) = 0"; // 0 = binary (case-sensitive)
                cmd.CommandText = loginquery;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("?", this.uname);
                cmd.Parameters.AddWithValue("?", this.upassword);


                OleDbDataReader reader = cmd.ExecuteReader();

                if (reader.Read() && !reader.IsDBNull(0))
                {
                    id = reader.GetInt32(0);
                }


            }
            catch (OleDbException oex)
            {
                // Optional: log or handle the error
                string msg = oex.Message;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }

            return id;

        }
        public bool UpdateUser(int uid, string uname, string password, double calorie)
        {
            string query = @"
            UPDATE [tblUser] 
            SET [password] = ?, [goalCalorie] = ?
            WHERE [userId] = ?";

            try
            {
                cmd.CommandText = query;
                cmd.Parameters.Clear(); // Clear previous parameters if reused
                cmd.Connection = con;

                cmd.Parameters.AddWithValue("?", password);
                cmd.Parameters.AddWithValue("?", calorie);
                cmd.Parameters.AddWithValue("?", uid);
                cmd.Parameters.AddWithValue ("?", uname);


                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch (OleDbException oex)
            {
                // Optional: log error message
                string msg = oex.Message;
                return false;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }
    }
}
