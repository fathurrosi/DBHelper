using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Data.Odbc;
//using MySql.Data.MySqlClient;


namespace DataAccessLayer
{
    public sealed class DBFactory
    {
        private DBFactory() { }
        public static IDbConnection GetConnection(DataProvider providerType)
        {
            switch (providerType)
            {
                case DataProvider.SqlServer:
                    return new SqlConnection();
                case DataProvider.OleDb:
                    return new OleDbConnection();
                case DataProvider.Odbc:
                    return new OdbcConnection();
                //case DataProvider.MySql:
                //    return new MySqlConnection();
                default:
                    return null;
            }
        }

        public static IDbCommand GetCommand(DataProvider providerType)
        {
            switch (providerType)
            {
                case DataProvider.SqlServer:
                    return new SqlCommand();
                case DataProvider.OleDb:
                    return new OleDbCommand();
                case DataProvider.Odbc:
                    return new OdbcCommand();
                //case DataProvider.MySql:
                //    return new MySqlCommand();
                default:
                    return null;
            }
        }

        public static IDbDataAdapter GetDataAdapter(DataProvider providerType)
        {
            switch (providerType)
            {
                case DataProvider.SqlServer:
                    return new SqlDataAdapter();
                case DataProvider.OleDb:
                    return new OleDbDataAdapter();
                case DataProvider.Odbc:
                    return new OdbcDataAdapter();
                //case DataProvider.MySql:
                //    return new MySqlDataAdapter();

                default:
                    return null;
            }
        }

        public static IDbDataParameter GetDBParameter(DataProvider providerType)
        {
            switch (providerType)
            {
                case DataProvider.SqlServer:
                    return new SqlParameter();
                case DataProvider.OleDb:
                    return new OleDbParameter();
                case DataProvider.Odbc:
                    return new OdbcParameter();
                //case DataProvider.MySql:
                //    return new MySqlParameter();

                default: return null;
            }
        }

        public static IDataParameter GetParameter(DataProvider providerType = DataProvider.SqlServer)
        {

            switch (providerType)
            {
                case DataProvider.SqlServer:
                    return new SqlParameter();
                case DataProvider.OleDb:
                    return new OleDbParameter();
                case DataProvider.Odbc:
                    return new OdbcParameter();
                //case DataProvider.MySql:
                //    return new MySqlParameter();
                default: return null;
            }
        }
    }

}
