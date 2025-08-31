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
    public partial class frmBook : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnection dbcon = new DBConnection();
        SqlDataReader dr;
        frmBookList flist;

       

        public frmBook(frmBookList frm)
        {
            cn = new SqlConnection(dbcon.MyConnection());
            InitializeComponent();           
            flist = frm;
            
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure you want to save this product?", "Save Product", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string bid = ""; string cid = "";
                    cn.Open();
                    cm = new SqlCommand("Select id from tblBrand where brand like '" + cboBrand.Text + "'", cn);
                    dr = cm.ExecuteReader();
                    dr.Read();
                    if (dr.HasRows) { bid = dr[0].ToString(); }
                    dr.Close();
                    cn.Close();


                    cn.Open();
                    cm = new SqlCommand("Select id from tblCategory where category like '" + cboCategory.Text + "'", cn);
                    dr = cm.ExecuteReader();
                    dr.Read();
                    if (dr.HasRows) { cid = dr[0].ToString(); }
                    dr.Close();
                    cn.Close();


                    //insertion
                    cn.Open();
                    cm = new SqlCommand("INSERT INTO tblBook(pcode, title, author, date, brand, category, isbn)VALUES(@pcode,@title,@author,@date,@brand,@category,@isbn)", cn);
                    cm.Parameters.AddWithValue("@pcode", txtPcode.Text);
                    cm.Parameters.AddWithValue("@title", txtTitle.Text);
                    cm.Parameters.AddWithValue("@author", txtAuthor.Text);
                    cm.Parameters.AddWithValue("@date", txtDate.Text);
                    cm.Parameters.AddWithValue("@brand", bid);
                    cm.Parameters.AddWithValue("@category", cid);
                    cm.Parameters.AddWithValue("@isbn", txtISBN.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Product has been succesfully saved. ");
                    Clear();
                    flist.BookRecords();

                    this.Dispose();
                }
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }
    

        public void LoadCategory()
        {
            cboCategory.Items.Clear();
            cn.Open();
            cm = new SqlCommand("select category from tblCategory", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                cboCategory.Items.Add(dr[0].ToString());
            }
            dr.Close();
            cn.Close();

        }
        public void LoadBrand()
        {
            cboBrand.Items.Clear();
            cn.Open();
            cm = new SqlCommand("select brand from tblBrand", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                cboBrand.Items.Add(dr[0].ToString());
            }
            dr.Close();
            cn.Close();

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        public void Clear()
        {
            txtTitle.Clear();
            txtAuthor.Clear();
            txtDate.Clear();
            txtISBN.Clear();
            txtPcode.Clear();


            cboBrand.Text = "";
            cboCategory.Text = "";


            txtPcode.Focus();
            txtTitle.Focus();
            txtAuthor.Focus();
            txtISBN.Focus();

            btnSave.Enabled = true;
            btnUpdate.Enabled = false;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            
            try
            {
                if (MessageBox.Show("Are you sure you want to update this product?", "Update Product", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string bid = ""; string cid = "";
                    cn.Open();
                    cm = new SqlCommand("Select id from tblBrand where brand like '" + cboBrand.Text + "'", cn);
                    dr = cm.ExecuteReader();
                    dr.Read();
                    if (dr.HasRows) { bid = dr[0].ToString(); }
                    dr.Close();
                    cn.Close();


                    cn.Open();
                    cm = new SqlCommand("Select id from tblCategory where category like '" + cboCategory.Text + "'", cn);
                    dr = cm.ExecuteReader();
                    dr.Read();
                    if (dr.HasRows) { cid = dr[0].ToString(); }
                    dr.Close();
                    cn.Close();


                    cn.Open();
                    cm = new SqlCommand("UPDATE tblBook SET title=@title,author=@author,date=@date,brand=@brand,category=@category,isbn=@isbn where pcode like @pcode", cn);
                    cm.Parameters.AddWithValue("@pcode", txtPcode.Text);
                    cm.Parameters.AddWithValue("@title", txtTitle.Text);
                    cm.Parameters.AddWithValue("@author", txtAuthor.Text);
                    cm.Parameters.AddWithValue("@date", txtDate.Text);
                    cm.Parameters.AddWithValue("@brand", bid);
                    cm.Parameters.AddWithValue("@category",cid);
                    cm.Parameters.AddWithValue("@isbn", txtISBN.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Product has been succesfully updated. ");
                    Clear();
                    flist.BookRecords();
                    this.Dispose();
                }
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Dispose();
            Clear();
        }


        //============================================
    }
}
