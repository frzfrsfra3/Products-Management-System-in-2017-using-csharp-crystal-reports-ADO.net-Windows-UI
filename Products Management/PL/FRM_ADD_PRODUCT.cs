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
    public partial class FRM_ADD_PRODUCT : Form
    {
        public string state = "add";
        BL.CLS_PRODUCT prd = new BL.CLS_PRODUCT();
        public FRM_ADD_PRODUCT()
        {
            InitializeComponent();
            cmbCat.DataSource = prd.GET_ALL_CATEGORIES();
            cmbCat.DisplayMember = "DESCRIPTION_CAT";
            cmbCat.ValueMember = "ID_CAT";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //open file dialog
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "ملفات الصور |*.png;*.jpg;*.bmp;*.GIF";
            //if you select a pic show it in box
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pbox.Image = Image.FromFile(ofd.FileName);

            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (state == "add")
            {
                MemoryStream ms = new MemoryStream();
                pbox.Image.Save(ms, pbox.Image.RawFormat);
                byte[] byteImage = ms.ToArray();
                prd.ADD_PRODUCT(Convert.ToInt32(cmbCat.SelectedValue),
                    txtDes.Text, txtRef.Text, Convert.ToInt32(txtQte.Text),
                    txtPrice.Text, byteImage);
                MessageBox.Show("تممت الاضافة بنجاح ", "عملية الاضافة", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MemoryStream ms = new MemoryStream();
                pbox.Image.Save(ms, pbox.Image.RawFormat);
                byte[] byteImage = ms.ToArray();
                prd.UPDATE_PRODUCT(Convert.ToInt32(cmbCat.SelectedValue),
                    txtDes.Text, txtRef.Text, Convert.ToInt32(txtQte.Text),
                    txtPrice.Text, byteImage);
                MessageBox.Show("تمم التعديل بنجاح ", "عملية التعديل", MessageBoxButtons.OK, MessageBoxIcon.Information);
              
            }
            FRM_PRODUCTS.getMainForm.dataGridView1.DataSource = prd.GET_ALL_PRODUCTS();
            }

        private void txtRef_Validated(object sender, EventArgs e)
        {
            if (state == "add")
            {
                DataTable Dt = new DataTable();
                Dt = prd.VerifyProductID(txtRef.Text);
                if (Dt.Rows.Count > 0)
                {
                    MessageBox.Show("هذا المعرف موجود مسبقاَ ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtRef.Focus();
                    txtRef.SelectionStart = 0;
                    txtRef.SelectionLength = txtRef.TextLength;

                }
            }
           
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Close();
        }

       
    }
}
