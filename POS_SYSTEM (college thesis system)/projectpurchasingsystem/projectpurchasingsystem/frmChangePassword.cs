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
    public partial class frmChangePassword : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnection db = new DBConnection();
        frmPOS f;
        public frmChangePassword(frmPOS frm)
        {
            InitializeComponent();
            cn = new SqlConnection(db.MyConnection());
            f = frm;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            String action = "Change Password";
            cn.Open();
            cm = new SqlCommand("insert into tbltrailmodule (username, date, action)values(@username, @date, @action)", cn);
            cm.Parameters.AddWithValue("@username", f.lblUser.Text);
            cm.Parameters.AddWithValue("date", DateTime.Now.ToString("yyyyMMdd"));
            cm.Parameters.AddWithValue("@action", action + " " + " Name: " + " " + f.lblName.Text);
            cm.ExecuteNonQuery();
            cn.Close();


            try
            {
                string _oldpass = db.GetPassword(f.lblUser.Text);
                if (_oldpass != txtOld.Text)
                {
                    MessageBox.Show("Old password does not match", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (txtNew.Text !=  txtConfirm.Text)
                {
                    MessageBox.Show("Confirm new password does not match", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                   if(MessageBox.Show("Change password?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        cn.Open();
                        cm = new SqlCommand("update tbluser set password =@password where username =@username", cn);
                        cm.Parameters.AddWithValue("@password", txtNew.Text);
                        cm.Parameters.AddWithValue("@username", f.lblUser.Text);
                        cm.ExecuteNonQuery();
                        cn.Close();
                        MessageBox.Show("Password has been successfully saved. ", "Save Changes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Dispose();

                    }
                }



            }catch(Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                
            }
        }
        //===========================================================
    }
}
