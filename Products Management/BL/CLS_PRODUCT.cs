using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
namespace Products_Management.BL
{
    class CLS_PRODUCT
    {
        public DataTable GET_ALL_CATEGORIES()
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            DataTable Dt = new DataTable();
            Dt = DAL.SelectData("GET_ALL_CATEGORIES", null);
            DAL.Close();
            return Dt;
        }
        //SAME NAME OF FUNCTION BETWEEN C#AND SQL NOT NESSESSARY
        public void ADD_PRODUCT(int ID_cat, string Label_product, string ID_product,
                                int Qte, string Price, byte[] img)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            //we need to open and close func because excutecommand func is void
            DAL.Open();
            SqlParameter[] param = new SqlParameter[6];
            param[0] = new SqlParameter("@ID_CAT", SqlDbType.Int);
            param[0].Value = ID_cat;
            param[1] = new SqlParameter("@ID_PRODUCT", SqlDbType.VarChar,30);
            param[1].Value = ID_product;
            param[2] = new SqlParameter("@LABEL", SqlDbType.VarChar,30);
            param[2].Value = Label_product;
            param[3] = new SqlParameter("@QTE", SqlDbType.Int);
            param[3].Value = Qte;
            param[4] = new SqlParameter("@PRICE", SqlDbType.VarChar,30);
            param[4].Value = Price;
            param[5] = new SqlParameter("@IMG", SqlDbType.Image);
            param[5].Value = img;
            DAL.ExcuteCommand("ADD_PRODUCT", param);
            DAL.Close();
        }
        public void UPDATE_PRODUCT(int ID_cat, string Label_product, string ID_product,
                             int Qte, string Price, byte[] img)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            //we need to open and close func because excutecommand func is void
            DAL.Open();
            SqlParameter[] param = new SqlParameter[6];
            param[0] = new SqlParameter("@ID_CAT", SqlDbType.Int);
            param[0].Value = ID_cat;
            param[1] = new SqlParameter("@ID_PRODUCT", SqlDbType.VarChar, 30);
            param[1].Value = ID_product;
            param[2] = new SqlParameter("@LABEL", SqlDbType.VarChar, 30);
            param[2].Value = Label_product;
            param[3] = new SqlParameter("@QTE", SqlDbType.Int);
            param[3].Value = Qte;
            param[4] = new SqlParameter("@PRICE", SqlDbType.VarChar, 30);
            param[4].Value = Price;
            param[5] = new SqlParameter("@IMG", SqlDbType.Image);
            param[5].Value = img;
            DAL.ExcuteCommand("UPDATE_PRODUCT", param);
            DAL.Close();
        }
        public DataTable VerifyProductID(string ID)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            DataTable Dt = new DataTable();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@ID", SqlDbType.VarChar,30);
            param[0].Value = ID;
            Dt = DAL.SelectData("VerifyProductID", param);
            DAL.Close();
            return Dt;
        }
        public DataTable GET_ALL_PRODUCTS()
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            DataTable Dt = new DataTable();
            Dt = DAL.SelectData("GET_ALL_PRODUCTS", null);
            DAL.Close();
            return Dt;
        }
        public DataTable SearchProduct(string ID)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            DataTable Dt = new DataTable();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@ID", SqlDbType.VarChar, 30);
            param[0].Value = ID;
            Dt = DAL.SelectData("SearchProduct", param);
            DAL.Close();
            return Dt;
        }
        public DataTable GET_IMAGE_PRODUCT(string ID)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            DataTable Dt = new DataTable();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@ID", SqlDbType.VarChar, 30);
            param[0].Value = ID;
            Dt = DAL.SelectData("GET_IMAGE_PRODUCT", param);
            DAL.Close();
            return Dt;
        }
        public void DeleteProduct(string ID)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            //we need to open and close func because excutecommand func is void
            DAL.Open();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@ID", SqlDbType.VarChar,30);
            param[0].Value = ID;

            DAL.ExcuteCommand("DeleteProduct", param);
            DAL.Close();
        }
    }
}
