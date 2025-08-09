using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Collections.ObjectModel;

namespace DataAccessLayer
{
    public interface IDataMapper<T>
    {
        T Map(IDataReader reader);
    }

    public interface IDBHelper
    {
        bool Disposed { get; }
        /// <summary>
        /// Get and Set Command Type (Store Procedure, Text, Direct Table)
        /// </summary>
        CommandType CommandType { get; set; }
        /// <summary>
        /// Get and Set Command Text (sql query)
        /// </summary>
        string CommandText { get; set; }
        /// <summary>
        ///Get Current data adapter
        /// </summary>
        IDbDataAdapter DataAdapter { get; }
        /// <summary>
        /// Get Current Connection
        /// </summary>
        IDbConnection Connection { get; }
        /// <summary>
        /// Get transaction
        /// </summary>
        IDbTransaction Transaction { get; }
        /// <summary>
        /// Get current Command
        /// </summary>
        IDbCommand Command { get; }
        /// <summary>
        /// Get Type Of Provider
        /// </summary>
        DataProvider DataProvider { get; }
        /// <summary>
        /// Open Connection
        /// </summary>
        void Open();
        /// <summary>
        /// Bigin Trans
        /// </summary>
        void BeginTransaction();
        /// <summary>
        /// Commit trans
        /// </summary>
        void CommitTransaction();
        /// <summary>
        /// Roll back trans
        /// </summary>
        void RollbackTransaction();
        /// <summary>
        /// Add paramters (sql parameter name, value of parameter)
        /// </summary>
        /// <param name="paramName"></param>
        /// <param name="objValue"></param>
        void AddParameter(string paramName, object objValue);
        void AddParameter(string paramName, object objValue, ParameterDirection direction);
        void AddParameter(string paramName, object objValue, ParameterDirection direction, DbType dbType);
        void AddSQLParameter(string paramName, object objValue, ParameterDirection direction, SqlDbType dbType);

        /// <summary>
        /// Clear parameter (sql parameter)
        /// </summary>
        void Clear();
        /// <summary>
        /// dispose command (kill object)
        /// </summary>
        void Dispose();
        void Close();

    }
}
