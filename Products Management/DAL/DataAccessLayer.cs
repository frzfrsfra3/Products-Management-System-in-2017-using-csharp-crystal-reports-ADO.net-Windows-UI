using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
namespace Products_Management.DAL
{
    class DataAccessLayer
    {
        SqlConnection sqlconnection; //to conect to db
    //copy object
        public DataAccessLayer()
        {
            string mode = Properties.Settings.Default.Mode;
            if (mode == "SQL")
            {
                sqlconnection = new SqlConnection(@"Server=" + Properties.Settings.Default.Server + "; Database=" + Properties.Settings.Default.Database + "; Integrated Security=false; User ID=" + Properties.Settings.Default.ID + "; Password=" + Properties.Settings.Default.Password);
            }
            else
            {
                sqlconnection = new SqlConnection(@"Server=" + Properties.Settings.Default.Server + "; Database=" + Properties.Settings.Default.Database + "; Integrated Security=true");
            }
                //for other computer we write . instead feras ..
          
        }
          //mothed to open the connection
            public void Open()
            {
                if(sqlconnection.State!= ConnectionState.Open)
                {
                    sqlconnection.Open();
                }
            }
            //mothed to close the connection
            public void Close()
            {
                if (sqlconnection.State == ConnectionState.Open)
                {
                    sqlconnection.Close();
                }
            }
        //mothed to read data from db ,it can dataset or datatable
            public DataTable SelectData(string stored_procedure, SqlParameter[] param)
            {//name,return of name
                SqlCommand sqlcmd = new SqlCommand();
                sqlcmd.CommandType = CommandType.StoredProcedure;
                sqlcmd.CommandText = stored_procedure;
                sqlcmd.Connection = sqlconnection;
                //to excute the select
                if (param != null)
                {
                    for (int i = 0; i < param.Length; i++)
                    {
                        sqlcmd.Parameters.Add(param[i]);
                    }
                }
                SqlDataAdapter da = new SqlDataAdapter(sqlcmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        //method to insert ,upt,del data
            public void ExcuteCommand(string stored_procedure, SqlParameter[] param)
            {//name,return of name
                SqlCommand sqlcmd = new SqlCommand();
                sqlcmd.CommandType = CommandType.StoredProcedure;
                sqlcmd.CommandText = stored_procedure;
                sqlcmd.Connection = sqlconnection;
                //to excute the comand
                if (param != null)
                {
                   
                        sqlcmd.Parameters.AddRange(param);
                    
                }
                sqlcmd.ExecuteNonQuery();
               
            }    
        //data set is many datatables
    }
}
