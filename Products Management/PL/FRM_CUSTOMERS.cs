using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
namespace Products_Management.PL
{
    public partial class FRM_CUSTOMERS : Form
    {
        int ID, Position;
        BL.CLS_CUSTOMERS cust = new BL.CLS_CUSTOMERS();
        public FRM_CUSTOMERS()
        {
            InitializeComponent();
            this.dgList.DataSource = cust.GET_ALL_CUSTOMERS();
            dgList.Columns[0].Visible = false;
            dgList.Columns[5].Visible = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                byte[] Picture;
                if (pbox.Image == null)
                {
                    Picture = new byte[0];
                    cust.ADD_CUSTOMER(txtFirstname.Text, txtLastname.Text, txtTel.Text, txtEmail.Text, Picture, "without_image");
                    MessageBox.Show("تمت الاضافة بنجاح", "الاضافة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.dgList.DataSource = cust.GET_ALL_CUSTOMERS();

                }
                else
                {
                    MemoryStream ms = new MemoryStream();
                    pbox.Image.Save(ms, pbox.Image.RawFormat);
                    Picture = ms.ToArray();
                    cust.ADD_CUSTOMER(txtFirstname.Text, txtLastname.Text, txtTel.Text, txtEmail.Text, Picture, "with_image");
                    MessageBox.Show("تمت الاضافة بنجاح", "الاضافة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.dgList.DataSource = cust.GET_ALL_CUSTOMERS();
                }
            }
            catch
            {
                return; //to avoid problem and continue
            }
            finally
            {
                btnAdd.Enabled = false;
                btnNew.Enabled = true;
            }
            }

        private void pbox_Click(object sender, EventArgs e)
        {
            OpenFileDialog op = new OpenFileDialog();
            op.Filter = "ملفات الصور |*.png;*.jpg;*.bmp;*.GIF";
            //if you select a pic show it in box
            if (op.ShowDialog() == DialogResult.OK)
            {
                pbox.Image = Image.FromFile(op.FileName);

            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtFirstname.Clear();
            txtLastname.Clear();
            txtTel.Clear();
            txtEmail.Clear();
            pbox.Image = null;
            txtFirstname.Focus();
            btnAdd.Enabled = true;
            btnNew.Enabled = false;
        }

        private void txtFirstname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtLastname.Focus();
            }
        }

        private void txtLastname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtTel.Focus();
            }
        }

        private void txtTel_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtEmail.Focus();
            }
        }

        private void txtEmail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnAdd.Focus();
            }
        }

        private void dgList_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                pbox.Image = null; //to clean the pic after every changes
                ID =Convert.ToInt32( dgList.CurrentRow.Cells[0].Value);
                this.txtFirstname.Text = dgList.CurrentRow.Cells[1].Value.ToString();
                this.txtLastname.Text = dgList.CurrentRow.Cells[2].Value.ToString();
                this.txtTel.Text = dgList.CurrentRow.Cells[3].Value.ToString();
                this.txtEmail.Text = dgList.CurrentRow.Cells[4].Value.ToString();
                byte[] Picture = (byte[])dgList.CurrentRow.Cells[5].Value;
                MemoryStream ms = new MemoryStream(Picture);
                pbox.Image = Image.FromStream(ms);
            }
            catch
            {
                return;
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            dgList.DataSource = cust.Search_customers(txtSearch.Text);
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnOk_Click(sender, e);
            }
        } //to move between elements
        void Navigate(int Index) //change by number 
        {
           // pbox.Image = null;
           // DataTable dt = cust.GET_ALL_CUSTOMERS();
           // DataRowCollection drc = dt.Rows; //to store rows of data table
           // txtFirstname.Text = dt.Rows[Index][1].ToString();
           //txtLastname.Text = dt.Rows[Index][2].ToString();
           // txtTel.Text = dt.Rows[Index][3].ToString();
           // txtEmail.Text = dt.Rows[Index][4].ToString();
           // byte[] Picture = (byte[])dt.Rows[Index][5];
           // MemoryStream ms = new MemoryStream(Picture);
           // pbox.Image = Image.FromStream(ms);
            try
            {
                pbox.Image = null;
                //  DataTable dt = cust.GET_ALL_CUSTOMERS();
                DataRowCollection drc = cust.GET_ALL_CUSTOMERS().Rows; //to store rows of data table
                ID = Convert.ToInt32(drc[Index][0]);
                txtFirstname.Text = drc[Index][1].ToString();
                txtLastname.Text = drc[Index][2].ToString();
                txtTel.Text = drc[Index][3].ToString();
                txtEmail.Text = drc[Index][4].ToString();
                byte[] Picture = (byte[])drc[Index][5];
                MemoryStream ms = new MemoryStream(Picture);
                pbox.Image = Image.FromStream(ms);
            }
            catch
            {
                return;
            }
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            Navigate(0);
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
           Position = cust.GET_ALL_CUSTOMERS().Rows.Count - 1;
           Navigate(Position);
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {//we added the condition becuse if condition=-1 is mean is error
            if (Position == 0)
            {
                MessageBox.Show("هذا أول عنصر  ");
                return;
            }
            Position -= 1;
            Navigate(Position);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (Position == cust.GET_ALL_CUSTOMERS().Rows.Count-1)
            {
                MessageBox.Show("هذا أخر عنصر  ");
                return;
            }
            Position += 1;
            Navigate(Position);
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            try
            {

                if (ID == 0)
                {
                    MessageBox.Show("العميل المراد تعديله غير موجود ");
                    return;
                }
                byte[] Picture;
                if (pbox.Image == null)
                {
                    Picture = new byte[0];
                    cust.EDIT_CUSTOMER (txtFirstname.Text, txtLastname.Text, txtTel.Text, txtEmail.Text, Picture, "without_image",ID);
                    MessageBox.Show("تمت عملية التعديل بنجاح", "عملية التعديل", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.dgList.DataSource = cust.GET_ALL_CUSTOMERS();

                }
                else
                {
                    MemoryStream ms = new MemoryStream();
                    pbox.Image.Save(ms, pbox.Image.RawFormat);
                    Picture = ms.ToArray();
                    cust.EDIT_CUSTOMER(txtFirstname.Text, txtLastname.Text, txtTel.Text, txtEmail.Text, Picture, "with_image",ID);
                    MessageBox.Show("تمت عملية التعديل بنجاح", "عملية التعديل", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.dgList.DataSource = cust.GET_ALL_CUSTOMERS();
                }
            }
            catch
            {
                return; //to avoid problem and continue
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (ID == 0)
            {
                MessageBox.Show("العميل المراد حذفه غير موجود ");
                return;
            }
            if (MessageBox.Show("هل تريد حذف هذا العميل ", "عملية الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                MessageBox.Show("تمت عملية الحذف بنجاح", "عملية الحذف", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.dgList.DataSource = cust.GET_ALL_CUSTOMERS();
               
                cust.DELETE_CUSTOMER(ID);
            }
        }
      
    }
}
