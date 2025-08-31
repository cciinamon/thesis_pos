using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace projectpurchasingsystem
{
    public partial class frmUserAccount : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnection dbcon = new DBConnection();
        SqlDataReader dr;
        Form1 f;


        public frmUserAccount(Form1 f)
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            this.f = f;


            LoadRecords();
            LoadTrailModule();
            timer1.Start();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void frmUserAccount_Resize(object sender, EventArgs e)
        {
          //  metroTabControl1.Left = (this.Width - metroTabControl1.Width) / 1;
           // metroTabControl1.Top = (this.Height - metroTabControl1.Width) / 1;

        }

        private void frmUserAccount_Load(object sender, EventArgs e)
        {
            
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //======================================================================================================================
            String action = "Create New Account";
            cn.Open();
            cm = new SqlCommand("insert into tbltrailmodule (username, date, action)values(@username, @date, @action)", cn);
            cm.Parameters.AddWithValue("@username", f.lblUser.Text);
            cm.Parameters.AddWithValue("date", DateTime.Now.ToString("yyyyMMdd"));
            cm.Parameters.AddWithValue("@action", action + " " + txtUser.Text);
            cm.ExecuteNonQuery();
            cn.Close();


            //=========================================================================================================================
            try
            {
                if(txtPass.Text != txtRetype.Text)
                {
                    MessageBox.Show("Password does not match!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                cn.Open();
                cm = new SqlCommand("insert into tblUser (username, password, role, name, datecreated)values(@username, @password, @role, @name,@datecreated)",cn);
                cm.Parameters.AddWithValue("@username", txtUser.Text);
                cm.Parameters.AddWithValue("@password", txtPass.Text);
                cm.Parameters.AddWithValue("@role", cbRole.Text);
                cm.Parameters.AddWithValue("@name", txtName.Text);
                cm.Parameters.AddWithValue("@datecreated", DateTime.Now.ToString("yyyyMMdd"));
                cm.ExecuteNonQuery();
                cn.Close();
                MessageBox.Show("New account has been saved!");
                Clear();




            }catch(Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        public void Clear()
        {
            txtName.Clear();
            txtPass.Clear();
            txtRetype.Clear();
            txtUser.Clear();
            cbRole.Text = "";
            txtName.Focus();

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if(txtOld1.Text != f._pass)
                {
                    MessageBox.Show("Old Password does not match!. ", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                if (txtNew1.Text != txtRetype1.Text)
                {
                    MessageBox.Show("New Password does not match!. ", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

             

                cn.Open();
                cm = new SqlCommand("update tbluser set password=@password where username=@username", cn);
                cm.Parameters.AddWithValue("@password", txtNew1.Text);
                cm.Parameters.AddWithValue("@username", txtUser1.Text);
                cm.ExecuteNonQuery();
                cn.Close();          
                MessageBox.Show("New Password has been successfully changed. ", "Changed Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
               
                txtOld1.Clear();
                txtRetype1.Clear();
                txtNew1.Clear();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtUser2_TextChanged(object sender, EventArgs e)
        {
            try
            {
                cn.Open();
                cm = new SqlCommand("select * from tbluser where username = @username", cn);
                cm.Parameters.AddWithValue("@username", txtUser2.Text);
                dr = cm.ExecuteReader();
                dr.Read();
                if (dr.HasRows)
                {
                    checkBox1.Checked = bool.Parse(dr["isactive"].ToString());
                }else
                {
                    checkBox1.Checked = false;
                }
                dr.Close();
                cn.Close();
            }catch(Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        

        private void button4_Click(object sender, EventArgs e)
        {
            //====================================================================================
            String action = "Deactivate/Update Account";
            cn.Open();
            cm = new SqlCommand("insert into tbltrailmodule (username, date, action)values(@username, @date, @action)", cn);
            cm.Parameters.AddWithValue("@username", f.lblUser.Text);
            cm.Parameters.AddWithValue("date", DateTime.Now.ToString("yyyyMMdd"));
            cm.Parameters.AddWithValue("@action", action + " " + txtUser2.Text);
            cm.ExecuteNonQuery();
            cn.Close();
            LoadTrailModule();

            //====================================================================================
            try
            {
                bool found = true;
                cn.Open();
                cm = new SqlCommand("select * from tbluser where username = @username", cn);
                cm.Parameters.AddWithValue("@username", txtUser2.Text);
                dr = cm.ExecuteReader();
                dr.Read();
                if (dr.HasRows) { found = true; } else { found = false; }              
                dr.Close();
                cn.Close();

                if (found == true)
                {

                    cn.Open();
                    cm = new SqlCommand("update tbluser set isactive =@isactive where username =@username", cn);
                    cm.Parameters.AddWithValue("@isactive", checkBox1.Checked.ToString());
                    cm.Parameters.AddWithValue("@username", txtUser2.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Account status has been successfully updated.", "Update status", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtUser2.Clear();
                    checkBox1.Checked = false;
                }
                else
                {
                    MessageBox.Show("Account do not exist!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            
            }catch(Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          
        }


        //=======================LOGIN-TIME-SESSION========================
        public void LoadRecords()
        {
            int i = 0;
            dataGridView1.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("select * from tbllogintime where username like '" + txtSearch.Text + "%'order by date", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i += 1;
                dataGridView1.Rows.Add(i, dr["id"].ToString(), dr["username"].ToString(),dr["date"].ToString());

            }
            cn.Close();
            dr.Close();

        }


        public void LoadTrailModule()
        {
            int i = 0;
            dataGridView2.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("select * from tbltrailmodule where username like '" + txtSearch2.Text + "%'order by date", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i += 1;
                dataGridView2.Rows.Add(i, dr["id"].ToString(), dr["username"].ToString(), DateTime.Parse(dr["date"].ToString()).ToShortDateString(), dr["action"].ToString());

            }
            cn.Close();
            dr.Close();

        }

        private void txtSearch_Click(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadRecords();
        }

        private void metroTextBox1_Click(object sender, EventArgs e)
        {

        }

        private void metroTextBox1_TextChanged(object sender, EventArgs e)
        {
            LoadTrailModule();
        }

        public void LoadAccounts()
        {
            int i = 0;
            dataGridView3.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("select username, role,name,datecreated,isactive from tblUser order by username", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i += 1;
                dataGridView3.Rows.Add(i,  dr["username"].ToString(), dr["role"].ToString(), dr["name"].ToString(), dr["datecreated"].ToString(), dr["isactive"].ToString());

            }
            cn.Close();
            dr.Close();

        }

        private void lbldate_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            DateTime time = DateTime.Now;
            this.lbldate.Text = time.ToString();
        }




        //=====================================================
    }
}
