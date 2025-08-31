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
    public partial class frmStore : Form
    {
        SqlConnection cn;
        SqlCommand cm;
        SqlDataReader dr;
        DBConnection db = new DBConnection();

        Form1 f;
        public frmStore(Form1 f)
        {
            InitializeComponent();
            cn = new SqlConnection(db.MyConnection());
            this.f = f;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        public void LoadRecords()
        {
            cn.Open();
            cm = new SqlCommand("select * from tblstore", cn);
            dr = cm.ExecuteReader();
            dr.Read();
            if (dr.HasRows)
            {
                txtAddress.Text = dr["address"].ToString();
                txtStore.Text = dr["store"].ToString();

            }else
            {
                txtStore.Clear();
                txtAddress.Clear();
            }
            dr.Close();
            cn.Close();
        }


        private void btnSave_Click(object sender, EventArgs e)
        {

            String action = "Update Store Details";
            cn.Open();
            cm = new SqlCommand("insert into tbltrailmodule (username, date, action)values(@username, @date, @action)", cn);
            cm.Parameters.AddWithValue("@username", f.lblUser.Text);
            cm.Parameters.AddWithValue("date", DateTime.Now.ToString("yyyyMMdd"));
            cm.Parameters.AddWithValue("@action", action);
            cm.ExecuteNonQuery();
            cn.Close();


            try
            {
                if(MessageBox.Show("Save Store Details?", "Store Details", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int count;
                    cn.Open();
                    cm = new SqlCommand("select count (*) from tblstore ", cn);
                    count = int.Parse(cm.ExecuteScalar().ToString());
                    cn.Close();

                    if (count > 0)
                    {
                        cn.Open();
                        cm = new SqlCommand("update tblstore set store= @store, address= @address", cn);
                        cm.Parameters.AddWithValue("@store", txtStore.Text);
                        cm.Parameters.AddWithValue("@address", txtAddress.Text);
                        cm.ExecuteNonQuery();
                        
                     
                    }else
                    {
                        cn.Open();
                        cm = new SqlCommand("insert into tblstore (store,address)values(@store,@address)", cn);
                        cm.Parameters.AddWithValue("@store", txtStore.Text);
                        cm.Parameters.AddWithValue("@address", txtAddress.Text);
                        cm.ExecuteNonQuery();
                       
                    }
                    MessageBox.Show("Store details has been successfully saved!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cn.Close();
                }


            }catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

      
        
        //=======================================================
    }
}
