using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Products_Management.PL
{
    public partial class FRM_ADD_USER : Form
    {
        public FRM_ADD_USER()
        {
            InitializeComponent();
        }

      

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtID.Text == string.Empty || txtPWD.Text == string.Empty || txtPWDConfirm.Text == string.Empty
                || txtfullName.Text == string.Empty)
            {
                MessageBox.Show("الرجاء ملىء جميع الحقول", " تنبيه ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (txtPWD.Text != txtPWDConfirm.Text)
            {
                MessageBox.Show("الرجاء كلمتي المرور ليست متطابقتان", " تنبيه ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (btnSave.Text == "حفظ المستخدم")
            {
                BL.CLS_LOGIN user = new Products_Management.BL.CLS_LOGIN();
                user.ADD_USER(txtID.Text, txtfullName.Text, txtPWD.Text, cmbType.Text);
                MessageBox.Show("تم اضافة المستخدم بنجاح", "عملية اضافة المستخدم", MessageBoxButtons.OK, MessageBoxIcon.Information);
              
            }
            else if (btnSave.Text == "تعديل المستخدم")
            {
                BL.CLS_LOGIN user = new Products_Management.BL.CLS_LOGIN();
                user.EDIT_USER(txtID.Text, txtfullName.Text, txtPWD.Text, cmbType.Text);
                MessageBox.Show("تم تعديل المستخدم بنجاح", "عملية تعديل المستخدم", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            txtID.Clear();
            txtfullName.Clear();
            txtPWD.Clear();
            txtPWDConfirm.Clear();
            txtID.Focus();
        }

        private void txtPWDConfirm_Validated(object sender, EventArgs e)
        {
            if (txtPWD.Text != txtPWDConfirm.Text)
            {
                MessageBox.Show("الرجاء كلمتي المرور ليست متطابقتان", " تنبيه ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

        }

      
    }
}
