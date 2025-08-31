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
    public partial class frmBookList : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnection dbcon = new DBConnection();
        SqlDataReader dr;

        Form1 f;

        public frmBookList(Form1 f)
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            this.f = f;

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            frmBook frm = new frmBook(this);
            frm.btnSave.Enabled = true;
            frm.btnUpdate.Enabled = false;
            frm.LoadCategory();
            frm.LoadBrand();
            frm.ShowDialog();
        }

        public void BookRecords()
        {
            int i = 0;
            dataGridView1.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("Select p.pcode, p.title, p.author, p.date, b.brand, c.category, p.isbn from tblBook as p inner join tblBrand as b on b.id = p.brand inner join tblCategory as c on c.id = p.category order by pcode", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i += 1;
                dataGridView1.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString());
            }
            dr.Close();
            cn.Close();
        }

        public void LoadRecords()
        {
            int i = 0;
            dataGridView1.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("Select pcode, title, author, date, brand, category, isbn from tblBook where title like '" + txtSearch.Text + "%'", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i++;
                dataGridView1.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString());
            }
            dr.Close();
            cn.Close();

        }

        private void txtSearch_Click(object sender, EventArgs e)
        {
            BookRecords();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dataGridView1.Columns[e.ColumnIndex].Name;
            if (colName == "Edit")
            {
                frmBook frm = new frmBook(this);
                frm.btnSave.Enabled = false;
                frm.btnUpdate.Enabled = true;

                frm.txtPcode.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                frm.txtTitle.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                frm.txtAuthor.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                frm.cboBrand.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
                frm.cboCategory.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
                frm.txtDate.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
                frm.txtISBN.Text = dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();                
                frm.ShowDialog();
            }
            //else
            //{
            //    if (MessageBox.Show("Are you sure you want to delete this record", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            //    {
            //        cn.Open();
            //        cm = new SqlCommand("delete from tblBook where title like '" + dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString() + "'", cn);
            //        cm.ExecuteNonQuery();
            //        cn.Close();
            //        LoadRecords();


            //    }
            
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadRecords();
        }

        private void txtSearch_Click_1(object sender, EventArgs e)
        {
            LoadRecords();
        }


        //=======================================================
    }
}
