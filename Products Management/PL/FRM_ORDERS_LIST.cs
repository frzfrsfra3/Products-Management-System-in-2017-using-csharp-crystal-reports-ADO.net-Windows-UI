using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Products_Management.PL
{
    public partial class FRM_ORDERS_LIST : Form
    {
        BL.CLS_ORDERS order = new Products_Management.BL.CLS_ORDERS();
        public FRM_ORDERS_LIST()
        {
            InitializeComponent();
            this.dgvOrders.DataSource = order.SearchOrder("");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.dgvOrders.DataSource = order.SearchOrder(textBox1.Text);
            }
            catch
            {
                return;
            }
        }
        private void button88_Click(object sender, EventArgs e)
        {
            //get the last bill
            this.Cursor = Cursors.WaitCursor;
            int id_order = Convert.ToInt32(dgvOrders.CurrentRow.Cells[0].Value);
            RPT.rpt_orders report = new RPT.rpt_orders();
            RPT.FRM_RPT_PRODUCT frm = new RPT.FRM_RPT_PRODUCT();
            report.SetDataSource(order.GetOrderDetails(id_order));
            frm.crystalReportViewer1.ReportSource = report;
            frm.ShowDialog();
            this.Cursor = Cursors.Default;
        }
    }
}
