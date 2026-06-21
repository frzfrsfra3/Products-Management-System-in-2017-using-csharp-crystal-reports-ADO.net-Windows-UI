using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
namespace Products_Management.BL
{
    class CLS_ORDERS
    {
        public DataTable GET_LAST_ORDER_ID()
        {
          DAL.  DataAccessLayer DAL = new DAL. DataAccessLayer();
            DataTable dt = new DataTable();
            dt = DAL.SelectData("GET_LAST_ORDER_ID", null);
            DAL.Close();
            return dt;
        }
        public DataTable GET_LAST_ORDER_FOR_PRINT()
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            DataTable dt = new DataTable();
            dt = DAL.SelectData("GET_LAST_ORDER_FOR_PRINT", null);
            DAL.Close();
            return dt;
        }
        public void ADD_ORDER(int ID_ORDER, DateTime DATE_ORDER, int COSTUMER_ID,
                               string DESRIPTION_ORDER, string SALESMAN)
        {
          DAL.  DataAccessLayer DAL = new DAL.DataAccessLayer();
            //we need to open and close func because excutecommand func is void
            DAL.Open();
            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@ID_ORDER", SqlDbType.Int);
            param[0].Value = ID_ORDER;
            param[1] = new SqlParameter("@DATE_ORDER", SqlDbType.DateTime);
            param[1].Value = DATE_ORDER;
            param[2] = new SqlParameter("@COSTUMER_ID", SqlDbType.Int);
            param[2].Value = COSTUMER_ID;
            param[3] = new SqlParameter("@DESRIPTION_ORDER", SqlDbType.VarChar, 250);
            param[3].Value = DESRIPTION_ORDER;
            param[4] = new SqlParameter("@SALESMAN", SqlDbType.VarChar,75);
            param[4].Value = SALESMAN;
         
            DAL.ExcuteCommand("ADD_ORDER", param);
            DAL.Close();
        }



        public void ADD_ORDER_DETAILS(string ID_PRODUCT, int ID_ORDER, int QTE,
                           string PRICE, double DISCOUNT,string AMOUNT,string TOTAL_AMOUNT)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            //we need to open and close func because excutecommand func is void
            DAL.Open();
            SqlParameter[] param = new SqlParameter[7];
            param[0] = new SqlParameter("@ID_PRODUCT", SqlDbType.VarChar,30);
            param[0].Value = ID_PRODUCT;
            param[1] = new SqlParameter("@ID_ORDER", SqlDbType.Int);
            param[1].Value = ID_ORDER;
            param[2] = new SqlParameter("@QTE", SqlDbType.Int);
            param[2].Value = QTE;
            param[3] = new SqlParameter("@PRICE", SqlDbType.VarChar, 50);
            param[3].Value = PRICE;
            param[4] = new SqlParameter("@DISCOUNT", SqlDbType.Float);
            param[4].Value = DISCOUNT;
            param[5] = new SqlParameter("@AMOUNT", SqlDbType.VarChar, 50);
            param[5].Value = AMOUNT;
            param[6] = new SqlParameter("@TOTAL_AMOUNT", SqlDbType.VarChar, 50);
            param[6].Value = TOTAL_AMOUNT;
            DAL.ExcuteCommand("ADD_ORDER_DETAILS", param);
            DAL.Close();
        }
        public DataTable VerifyQte(string ID_PRODUCT,int ENTERED_QTE)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            DataTable Dt = new DataTable();
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@ID_PRODUCT", SqlDbType.VarChar, 30);
            param[0].Value = ID_PRODUCT;
            param[1] = new SqlParameter("@ENTERED_QTE", SqlDbType.Int);
            param[1].Value = ENTERED_QTE;
            Dt = DAL.SelectData("VerifyQte", param);
            DAL.Close();
            return Dt;
        }
        public DataTable GetOrderDetails(int ID_ORDER)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            DataTable Dt = new DataTable();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@ID_ORDER", SqlDbType.VarChar, 30);
            param[0].Value = ID_ORDER;
           
            Dt = DAL.SelectData("GetOrderDetails", param);
            DAL.Close();
            return Dt;
        }
        public DataTable SearchOrder(string Criterion)
        {
            DAL.DataAccessLayer DAL = new DAL.DataAccessLayer();
            DataTable Dt = new DataTable();
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Criterion", SqlDbType.VarChar, 50);
            param[0].Value = Criterion;

            Dt = DAL.SelectData("SearchOrder", param);
            DAL.Close();
            return Dt;
        }
    }
}
