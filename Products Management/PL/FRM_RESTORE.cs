using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace Products_Management.PL
{
    public partial class FRM_RESTORE : Form
    {
        SqlConnection con = new SqlConnection(@"Server=FERAS-3889FF486\SQLEXPRESS; Database=master; Integrated Security=true");
        SqlCommand cmd;
        public FRM_RESTORE()
        {
            InitializeComponent();
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            string strQuery = "ALTER Database Product_DB set OFFLINE WITH ROLLBACK IMMEDIATE; Restore Database Product_DB from Disk='"+txtFileName.Text+"'";
            cmd = new SqlCommand(strQuery, con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("تم استعادة النسخة الاحتياطية بنجاح", "عملية استعادة النسخ الاحتياطي", MessageBoxButtons.OK, MessageBoxIcon.Information);
 
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                txtFileName.Text = openFileDialog1.FileName;
            }
        }
    }
}
