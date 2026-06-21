using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Products_Management.PL
{
    public partial class FRM_PRODUCT_LIST : Form
    {
        Products_Management.BL.CLS_PRODUCT prd = new Products_Management.BL.CLS_PRODUCT();
        public FRM_PRODUCT_LIST()
        {
            InitializeComponent();
            this.dgvProducts.DataSource = prd.GET_ALL_PRODUCTS();

        }

        private void dgvProducts_DoubleClick(object sender, EventArgs e)
        {
            Close();
        }
    }
}
