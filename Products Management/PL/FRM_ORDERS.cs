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
    public partial class FRM_ORDERS : Form
    {
        Products_Management.BL.CLS_ORDERS order = new Products_Management.BL.CLS_ORDERS();
        DataTable dt = new DataTable();
        void CalculateAmount()
        {
            if (txtPrice.Text != string.Empty && txtQte.Text != string.Empty)
            {
                //double Amount = Convert.ToDouble(txtPrice.Text) + Convert.ToInt32(txtQte.Text);
                //txtAmount.Text = Amount.ToString();
                txtAmount.Text = Convert.ToString(Convert.ToDouble(txtPrice.Text) * Convert.ToInt32(txtQte.Text));
            }
        }
        void ClearBoxes()
        {

            txtIDProduct.Clear();
            txtNameProduct.Clear();
            txtPrice.Clear();
            txtQte.Clear();
            txtAmount.Clear();
            txtDiscount.Clear();
            txtTotalAmount.Clear();
            btnBrowse.Focus();
        }
        void ClearData()
        {
            txt_ID_bill.Clear();
            txt_Des.Clear();
            dt_bill.ResetText();
            txt_salername.Clear();
            //for customer
            txt_IDcustomer.Clear();
            txt_firstname.Clear();
            txt_lastname.Clear();
            txt_email.Clear();
            txt_tel.Clear();
            pictureBox1.Image = null;
            ClearBoxes();
            txt_sum.Clear();
            dt.Clear();
            dgvProducts.DataSource = null;
            btn_savebuyas.Enabled = false;
            btn_newbuy.Enabled = true;
            btn_print_bill.Enabled = true;
        }
        void CalculateTotalAmount()
        {
            if (txtPrice.Text != string.Empty && txtQte.Text != string.Empty)
            {if (txtDiscount.Text !=string.Empty && txtAmount.Text!=string.Empty)
                {
                    double Discount = Convert.ToDouble(txtDiscount.Text);
                    double Amount = Convert.ToDouble(txtAmount.Text);
                    double TotalAmount = Amount - (Amount * Discount / 100);
                    txtTotalAmount.Text = TotalAmount.ToString();
                }
            }
        }
        void CreateDataTable()
        {
            dt.Columns.Add("معرف المنتوج");
            dt.Columns.Add("اسم المنتوج");
            dt.Columns.Add("ثمن المنتوج الواحد");
            dt.Columns.Add("الكمية");
            dt.Columns.Add("المبلغ العام");
            dt.Columns.Add("نسبة الخصم ");
            dt.Columns.Add("المبلغ الاجمالي");
            dgvProducts.DataSource = dt;
            //add button on grid view
           /* DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
            btn.HeaderText = "اختيار البحث ";
            btn.Text = "البحث";
            btn.UseColumnTextForButtonValue = true; 
          //  dvgProducts.Columns.Add(btn); view btn at end
            //if we btn at first
            dvgProducts.Columns.Insert(0, btn); */
        }
        void ResizeDGV()
        {
            this.dgvProducts.RowHeadersWidth = 80;
            this.dgvProducts.Columns[0].Width = 85;
            this.dgvProducts.Columns[1].Width = 123;
            this.dgvProducts.Columns[2].Width = 60;
            this.dgvProducts.Columns[3].Width = 111;
            this.dgvProducts.Columns[4].Width = 83;
            this.dgvProducts.Columns[5].Width = 84;
            this.dgvProducts.Columns[6].Width = 81;
        }
        public FRM_ORDERS()
        {
            InitializeComponent();
            CreateDataTable();
            ResizeDGV();
            txt_salername.Text = Program.SalesMan;
        }

        private void btn_newbuy_Click(object sender, EventArgs e)
        {
            this.txt_ID_bill.Text = order.GET_LAST_ORDER_ID().Rows[0][0].ToString();
            btn_newbuy.Enabled = false;
            btn_savebuyas.Enabled = true;
        }

        private void button6_Click(object sender, EventArgs e)
        {
        PL.  FRM_CUSTOMERS_LIST frm = new FRM_CUSTOMERS_LIST();
            frm.ShowDialog(); //show this dialog
            if (frm.dgvcustomers.CurrentRow.Cells[5].Value is DBNull)
            {
                MessageBox.Show("هذا العميل لايتوفر على صورة");

                this.txt_IDcustomer.Text = frm.dgvcustomers.CurrentRow.Cells[0].Value.ToString();
                this.txt_firstname.Text = frm.dgvcustomers.CurrentRow.Cells[1].Value.ToString();
                this.txt_lastname.Text = frm.dgvcustomers.CurrentRow.Cells[2].Value.ToString();
                this.txt_tel.Text = frm.dgvcustomers.CurrentRow.Cells[3].Value.ToString();
                this.txt_email.Text = frm.dgvcustomers.CurrentRow.Cells[4].Value.ToString();
                pictureBox1.Image = null;
                return;
            }
            
                this.txt_IDcustomer.Text = frm.dgvcustomers.CurrentRow.Cells[0].Value.ToString();
                this.txt_firstname.Text = frm.dgvcustomers.CurrentRow.Cells[1].Value.ToString();
                this.txt_lastname.Text = frm.dgvcustomers.CurrentRow.Cells[2].Value.ToString();
                this.txt_tel.Text = frm.dgvcustomers.CurrentRow.Cells[3].Value.ToString();
                this.txt_email.Text = frm.dgvcustomers.CurrentRow.Cells[4].Value.ToString();
                byte[] custPicture = (byte[])frm.dgvcustomers.CurrentRow.Cells[5].Value;
                ;
                MemoryStream ms = new MemoryStream(custPicture);
                pictureBox1.Image = Image.FromStream(ms);

            }

        private void button1_Click(object sender, EventArgs e)
        {
            ClearBoxes();
         PL.  FRM_PRODUCT_LIST frm = new PL.FRM_PRODUCT_LIST();
            frm.ShowDialog();
            this.  txtIDProduct.Text = frm.dgvProducts.CurrentRow.Cells[0].Value.ToString();
          this.  txtNameProduct.Text = frm.dgvProducts.CurrentRow.Cells[1].Value.ToString();
           this. txtPrice.Text = frm.dgvProducts.CurrentRow.Cells[3].Value.ToString();
           txtQte.Focus();
            
        }

        private void txtQte_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar!=8) //8 is backspace
            {
                e.Handled = true; //to prevent key char(writing)
            }

        }

        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            //we can put
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != Convert.ToChar(System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator))  //8 is backspace
            {
                e.Handled = true; //to prevent key char(writing)
            }

        }

        private void txtPrice_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtPrice.Text != string.Empty)
            {
                txtQte.Focus();
            }

        }

        private void txtQte_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && txtQte.Text != string.Empty)
            {
               txtDiscount .Focus();
            }

        }

        private void txtPrice_KeyUp(object sender, KeyEventArgs e)
        {
            CalculateAmount();
            CalculateTotalAmount();
           
        }

        private void txtQte_KeyUp(object sender, KeyEventArgs e)
        {
            CalculateAmount();
            CalculateTotalAmount();
        }

        private void txtDiscount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != Convert.ToChar(System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator))  //8 is backspace
            {
                e.Handled = true; //to prevent key char(writing)
            }
        }

        private void txtDiscount_KeyUp(object sender, KeyEventArgs e)
        {
            CalculateTotalAmount();
        }

        private void txtDiscount_KeyDown(object sender, KeyEventArgs e)
        {
           
            if (e.KeyCode == Keys.Enter)
            {
                if (order.VerifyQte(txtIDProduct.Text, Convert.ToInt32(txtQte.Text)).Rows.Count < 1)
                {
                    MessageBox.Show("ان الكمية التي قمت بادخالها لهذا المنتج غير متوفرة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                for (int i = 0; i < dgvProducts.Rows.Count - 1; i++)
                {
                    if (dgvProducts.Rows[i].Cells[0].Value.ToString() == txtIDProduct.Text)
                    {
                        MessageBox.Show("هذا المنتوج تم ادخاله مسبقاَ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }
                 
                }
                DataRow r = dt.NewRow();
              
                r[0] = txtIDProduct.Text;
                r[1] = txtNameProduct.Text;
                r[2] = txtPrice.Text;
                r[3] = txtQte.Text;
                r[4] = txtAmount.Text;
                r[5] = txtDiscount.Text;
                r[6] = txtTotalAmount.Text;
                dt.Rows.Add(r); //to add row
                dgvProducts.DataSource = dt;
                ClearBoxes();
                txt_sum.Text=
                    (from DataGridViewRow row in dgvProducts.Rows
                     where row.Cells[6].FormattedValue.ToString()!=string.Empty
                        select Convert.ToDouble(row.Cells[6].FormattedValue)).Sum().ToString() ;
            }
        }

        private void dgvProducts_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                txtIDProduct.Text = this.dgvProducts.CurrentRow.Cells[0].Value.ToString();
                txtNameProduct.Text = this.dgvProducts.CurrentRow.Cells[1].Value.ToString();
                txtPrice.Text = this.dgvProducts.CurrentRow.Cells[2].Value.ToString();
                txtQte.Text = this.dgvProducts.CurrentRow.Cells[3].Value.ToString();
                txtAmount.Text = this.dgvProducts.CurrentRow.Cells[4].Value.ToString();
                txtDiscount.Text = this.dgvProducts.CurrentRow.Cells[5].Value.ToString();
                txtTotalAmount.Text = this.dgvProducts.CurrentRow.Cells[6].Value.ToString();
                dgvProducts.Rows.RemoveAt(dgvProducts.CurrentRow.Index);
                txtQte.Focus();
            }
            catch
            {
                return;
            }
        }

        private void dgvProducts_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
               txt_sum.Text=
                    (from DataGridViewRow row in dgvProducts.Rows
                     where row.Cells[6].FormattedValue.ToString()!=string.Empty
                        select Convert.ToDouble(row.Cells[6].FormattedValue)).Sum().ToString() ;
            
        }

        private void تعديلToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dgvProducts_DoubleClick(sender, e);
        }

        private void حذفالسطرالحاليToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dgvProducts.Rows.RemoveAt(dgvProducts.CurrentRow.Index);
        }

        private void حذفالكلToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //for (int i = 0; i < dgvProducts.Rows.Count - 1; i++)
            //{
            //    dgvProducts.Rows.RemoveAt(dgvProducts.Rows[i].Index);
            //} //it was bad method to clear
            dt.Clear();
            dgvProducts.Refresh();
        }

        private void btn_savebuyas_Click(object sender, EventArgs e)
        {
            //CHECK VALUES
            if (txt_ID_bill.Text == string.Empty || txt_IDcustomer.Text == string.Empty || dgvProducts.Rows.Count < 1 || txt_Des.Text == string.Empty)
            {
                MessageBox.Show("الرجاء املأ البيانات الفارغة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //ADD INFO OF BILL
            order.ADD_ORDER(Convert.ToInt32(txt_ID_bill.Text), dt_bill.Value, Convert.ToInt32(txt_IDcustomer.Text), txt_Des.Text, txt_salername.Text);
            MessageBox.Show("تمت عملية الحفظ بنجاح", "عملية الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
           
            //ADD INSERTED PRODUCTS
            for (int i = 0; i < dgvProducts.Rows.Count - 1; i++)
            {
                order.ADD_ORDER_DETAILS(dgvProducts.Rows[i].Cells[0].Value.ToString(),
                    Convert.ToInt32(txt_ID_bill.Text),
                   Convert.ToInt32(dgvProducts.Rows[i].Cells[3].Value),
                    dgvProducts.Rows[i].Cells[2].Value.ToString(),
             Convert.ToInt32(     dgvProducts.Rows[i].Cells[5].Value),
                    dgvProducts.Rows[i].Cells[4].Value.ToString(),
                    dgvProducts.Rows[i].Cells[6].Value.ToString());
            }
            ClearData();
        }

        private void btn_print_bill_Click(object sender, EventArgs e)
        {
            //get the last bill
            this.Cursor = Cursors.WaitCursor;
            int id_order = Convert.ToInt32( order.GET_LAST_ORDER_FOR_PRINT().Rows[0][0]);
            RPT.rpt_orders report = new RPT.rpt_orders();
        RPT.FRM_RPT_PRODUCT frm = new RPT.FRM_RPT_PRODUCT();
            report.SetDataSource(order.GetOrderDetails(id_order));
            frm.crystalReportViewer1.ReportSource = report;
            frm.ShowDialog();
            this.Cursor = Cursors.Default;
        }

       
      



    }
    }
