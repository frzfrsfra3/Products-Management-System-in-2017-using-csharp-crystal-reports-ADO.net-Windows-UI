using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;
using System.Data.SqlClient;
namespace Products_Management.PL
{
    public partial class FRM_BACKUP : Form
    {
        SqlConnection con = new SqlConnection(@"Server=FERAS-3889FF486\SQLEXPRESS; Database=Product_DB; Integrated Security=true");
        SqlCommand cmd;
        public FRM_BACKUP()
        {
            InitializeComponent();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
           
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                txtFileName.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            string fileName = txtFileName.Text + "\\Product_DB" + DateTime.Now.ToShortDateString().Replace('/','-')
                + "-" +DateTime.Now.ToLongTimeString().Replace(':','-');
            string strQuery = "Backup Database Product_DB to Disk='"+ fileName+ ".bak'" ;
            cmd = new SqlCommand(strQuery, con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("تم انشاء النسخة الاحتياطية بنجاح", "عملية انشاء النسخ الاحتياطي", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
