using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using System.Configuration;
using System.Data.EntityClient;

namespace PCSMS
{
    public partial class Class_ChangeConnectionString
    {

        public static string CurrentConnection;

        public static string SetConnection(string dbName)
        {
            if (CurrentConnection != null)
            {
                string ConnectionString = null;
                System.Data.SqlClient.SqlConnection Con = new System.Data.SqlClient.SqlConnection(CurrentConnection);

                if (dbName == "PBASE")
                {
                    if (Con.Database.Length < 12)
                        dbName += "_" + Con.Database.Substring(Con.Database.IndexOf("_") + 1, Con.Database.Length - Con.Database.IndexOf("_") - 1);
                    else
                        dbName += "_" + Con.Database.Substring(Con.Database.IndexOf("_") + 1, Con.Database.LastIndexOf("_") - Con.Database.IndexOf("_") - 1);

                    ConnectionString = CurrentConnection.Replace(Con.Database, dbName);
                }
                else if (dbName == "PCSMS")
                {
                    if (Con.Database.Length < 12)
                        dbName += "_" + Con.Database.Substring(Con.Database.IndexOf("_") + 1, Con.Database.Length - Con.Database.IndexOf("_") - 1);
                    else
                        dbName += "_" + Con.Database.Substring(Con.Database.IndexOf("_") + 1, Con.Database.LastIndexOf("_") - Con.Database.IndexOf("_") - 1);

                    ConnectionString = CurrentConnection.Replace(Con.Database, dbName);
                }
                else if (dbName == "PSTUS")
                {
                    if (Con.Database.Length < 12)
                        dbName += "_" + Con.Database.Substring(Con.Database.IndexOf("_") + 1, Con.Database.Length - Con.Database.IndexOf("_") - 1);
                    else
                        dbName += "_" + Con.Database.Substring(Con.Database.IndexOf("_") + 1, Con.Database.LastIndexOf("_") - Con.Database.IndexOf("_") - 1);


                    ConnectionString = CurrentConnection.Replace(Con.Database, dbName);
                }
                else if (dbName == "PERP_BASE")
                {
                    ConnectionString = CurrentConnection.Replace(Con.Database, "PERP_BASE");
                }

                else if (dbName != "PERP_MAIN")
                    ConnectionString = CurrentConnection.Replace("PACNT", dbName);
                else
                    ConnectionString = CurrentConnection.Replace(Con.Database, dbName);
                return ConnectionString;
            }
            else
                return null;
        }


        //public enum DbName { PACNT, PBASE, PERP_MAIN, POFIC, PSTUS }
        //public static string CurrentConnection;
        //public static string SetConnection(DbName dbName)
        //{
        //    if (CurrentConnection != null)
        //    {
        //        string ConnectionString = null;
        //        System.Data.SqlClient.SqlConnection Con =
        //            new System.Data.SqlClient.SqlConnection(CurrentConnection);

        //        if (dbName.ToString() == "PBASE")
        //        {
        //            string DatabaseName = dbName.ToString();
        //            //   DatabaseName += "_" + Con.Database.Substring(Con.Database.IndexOf("_") + 1, Con.Database.LastIndexOf("_") - Con.Database.IndexOf("_") - 1);
        //            DatabaseName += "_" + Con.Database.Substring(Con.Database.IndexOf("_") + 1, Con.Database.Length - Con.Database.IndexOf("_") - 1);
        //            ConnectionString = CurrentConnection.Replace(Con.Database, DatabaseName);
        //        }
        //        else if (dbName.ToString() == "PSTUS")
        //        {
        //            string DatabaseName = dbName.ToString();
        //            DatabaseName += "_" + Con.Database.Substring(Con.Database.IndexOf("_") + 1, Con.Database.Length - Con.Database.IndexOf("_") - 1);
        //            ConnectionString = CurrentConnection.Replace(Con.Database, DatabaseName);
        //        }

        //        else
        //            ConnectionString = CurrentConnection.Replace(Con.Database, dbName.ToString());
        //        return ConnectionString;
        //    }
        //    else
        //        return null;
        //}

        public static string GenerateConnectionStringEntity(string connEntity)
        {
            // Initialize the SqlConnectionStringBuilder.  
            string dbServer = string.Empty;
            string dbName = string.Empty;
            // use it from previously built normal connection string  
            string connectString = connEntity;
            var sqlBuilder = new SqlConnectionStringBuilder(connectString);
            // Set the properties for the data source.  
            dbServer = sqlBuilder.DataSource;
            dbName = sqlBuilder.InitialCatalog;
            sqlBuilder.UserID = "Database_User_ID";
            sqlBuilder.Password = "Database_User_Password";
            sqlBuilder.IntegratedSecurity = false;
            sqlBuilder.MultipleActiveResultSets = true;
            // Build the SqlConnection connection string.  
            string providerString = Convert.ToString(sqlBuilder);
            // Initialize the EntityConnectionStringBuilder.  
            var entityBuilder = new EntityConnectionStringBuilder();
            //Set the provider name.  
            entityBuilder.Provider = "System.Data.SqlClient";
            // Set the provider-specific connection string.  
            entityBuilder.ProviderConnectionString = providerString;
            // Set the Metadata location.  
            entityBuilder.Metadata = @"res://*/EntityDataObjectName.csdl|  
    res: //*/EntityDataObjectName.ssdl|  
        res: //*/EntityDataObjectName.msl";
            return entityBuilder.ToString();
        }

    }
}
