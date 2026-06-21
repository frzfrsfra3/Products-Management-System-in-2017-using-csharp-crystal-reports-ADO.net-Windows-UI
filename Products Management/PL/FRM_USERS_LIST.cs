using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Products_Management.PL
{
    public partial class FRM_USERS_LIST : Form
    {
        BL.CLS_LOGIN login = new Products_Management.BL.CLS_LOGIN();
        public FRM_USERS_LIST()
        {
            InitializeComponent();
            this.dgvUsers.DataSource = login.SearchUsers("");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FRM_ADD_USER frm = new FRM_ADD_USER();
            frm.btnSave.Text = "حفظ المستخدم";
            frm.ShowDialog();
            this.dgvUsers.DataSource = login.SearchUsers("");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FRM_ADD_USER frm = new FRM_ADD_USER();
            frm.btnSave.Text = "تعديل المستخدم";
            frm.txtID.Text = dgvUsers.CurrentRow.Cells[0].Value.ToString();
            frm.txtPWD.Text = dgvUsers.CurrentRow.Cells[1].Value.ToString();
       frm.txtPWDConfirm.Text = dgvUsers.CurrentRow.Cells[1].Value.ToString();
            frm.cmbType.Text = dgvUsers.CurrentRow.Cells[2].Value.ToString();
            frm.txtfullName.Text = dgvUsers.CurrentRow.Cells[3].Value.ToString();

            frm.ShowDialog();
            this.dgvUsers.DataSource = login.SearchUsers("");
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            this.dgvUsers.DataSource = login.SearchUsers(txtSearch.Text);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل تريد بالفعل حذف المستخدم", "عملية الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
            {
                login.DELETE_USER(this.dgvUsers.CurrentRow.Cells[0].Value.ToString());
                MessageBox.Show("تم حذف المستخدم بنجاح", "عملية الحذف", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.dgvUsers.DataSource = login.SearchUsers("");
            }
        }
    }
}
