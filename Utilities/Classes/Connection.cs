using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Configuration;
using DBOperations;
using System.Data;
namespace Utilities
{
    public static class Connection
    {
        //    public static SqlConnection FACEIDConnectionString = new SqlConnection(ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString);
        // public static SqlConnection FACEIDConnectionString = new SqlConnection("Data Source=hodb01;Initial Catalog=faceid;Persist Security Info=True;User ID=userfaceid;Password=friday@$26");
        //  public static SqlConnection HMSConnection = new SqlConnection("Data Source=hodb01;Initial Catalog=NICVD_HelpDesk;Persist Security Info=True;User ID=helpdeskapp;Password=helpdeskapp@23");
        //public static SqlConnection HMSConnection = new SqlConnection("Data Source=PC-0789\\testserver2019;Initial Catalog=HIS_2612;Persist Security Info=True;User ID=sa;Password=Hankies12345!!");
        public static SqlConnection HMSConnection = new SqlConnection("Data Source=(localDB)\\MSSQLLOCALDB;Initial Catalog=HIS_2612;Integrated Security=SSPI;");


        /// <summary> Testing Server Connection
             /////public static SqlConnection HMSConnection = new SqlConnection("Data Source=SQLTEST01;Initial Catalog=HIS_Live2;Persist Security Info=True;User ID=test;Password=test1234");
        //    public static SqlConnection HMSConnection = new SqlConnection("Data Source=SQLTEST01;Initial Catalog=HIS_2612;Persist Security Info=True;User ID=test;Password=test1234");
        /// </summary>


        /// <summary Live Connnection>
        
        //public static SqlConnection HMSConnection = new SqlConnection("Data Source=Hodbserver-02;Initial Catalog=HIS;Persist Security Info=True;User ID=nicvderp;Password=nNewERP@24");
        /// </summary>
        public static SqlConnection FACEIDConnectionString = new DBOperations.DBRepository().Get_SQLClient_Prod_DB_Connection("hrm");

        

        public static string getProviderName()
        {
            //Get DQL Server Provider name
            return new DBRepository().getProviderName("sql");
        }

        public static IDbConnection getDBConnection()
        {
            //Provide the code to connect with appropriate DB
            return new DBRepository().GetDBConnection("test", "System.Data.SqlClient");
        }
    }
}
