using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DataAccessLayer
{
    public sealed class DBHelper : ClassBase<DBHelper>, IDBHelper, IDisposable
    {
        private IDbConnection _IDbConnection;
        private IDbCommand _IDbCommand;
        private DataProvider _DataProvider;
        private IDbTransaction _IDbTransaction = null;

        public DBHelper(DataProvider providerType, string connString)
        {
            this._DataProvider = providerType;
            this._IDbConnection = DBFactory.GetConnection(this._DataProvider);
            this._IDbConnection.ConnectionString = connString;
            this._IDbCommand = DBFactory.GetCommand(this._DataProvider);
        }

        public DBHelper()
        {
            this._DataProvider = ProviderType;
            this._IDbConnection = DBFactory.GetConnection(this._DataProvider);
            this._IDbConnection.ConnectionString = ConnectionString;
            this._IDbCommand = DBFactory.GetCommand(this._DataProvider);
        }

        /// <summary>
        /// Get Current Connenction
        /// </summary>
        public IDbConnection Connection
        {
            get
            {
                return _IDbConnection;
            }
        }

        /// <summary>
        /// Get Current Data Provider Type
        /// </summary>
        public DataProvider DataProvider
        {
            get
            {
                return _DataProvider;
            }
        }

        /// <summary>
        /// Get Current Command
        /// </summary>
        public IDbCommand Command
        {
            get
            {
                return _IDbCommand;
            }
        }

        /// <summary>
        /// Get Current Transaction
        /// </summary>
        public IDbTransaction Transaction
        {
            get
            {
                return _IDbTransaction;
            }
        }

        public void Open()
        {
            if (this._IDbConnection.State != ConnectionState.Open)
            {
                this._IDbConnection.Open();
                this._IDbCommand.Connection = this.Connection;
            }
        }

        public void Close()
        {
            if (_IDbConnection.State != ConnectionState.Closed)
                _IDbConnection.Close();
        }


        /// <summary>
        /// dispose object command
        /// </summary>
        public void Dispose()
        {
            this._IDbCommand = null;
            this._IDbTransaction = null;
            this._IDbConnection = null;

            GC.Collect();
        }

        /// <summary>
        /// Clear parameters
        /// </summary>
        public void Clear()
        {
            if (this._IDbCommand.Parameters != null)
                this._IDbCommand.Parameters.Clear();
        }

        /// <summary>
        /// add sql parameter
        /// </summary>
        /// <param name="paramName">@paramName</param>
        /// <param name="objValue">objValue</param>
        public void AddParameter(string paramName, object objValue)
        {
            IDataParameter parameter = DBFactory.GetParameter(this._DataProvider);
            parameter.ParameterName = paramName;
            parameter.Value = objValue;
            if ((parameter.Direction == ParameterDirection.InputOutput) && (parameter.Value == null))
            {
                parameter.Value = DBNull.Value;
            }

            if (this._IDbCommand.Parameters != null)
                this._IDbCommand.Parameters.Add(parameter);
        }

        public void AddParameter(string paramName, object objValue, ParameterDirection direction)
        {
            IDataParameter parameter = DBFactory.GetParameter(this._DataProvider);
            parameter.ParameterName = paramName;
            parameter.Direction = direction;
            parameter.DbType = DbType.Int32;
            
            if ((parameter.Direction == ParameterDirection.InputOutput) && (parameter.Value == null))
            {
                parameter.Value = DBNull.Value;
            }

            if (this._IDbCommand.Parameters != null)
                this._IDbCommand.Parameters.Add(parameter);
        }

        public void AddSQLParameter(string paramName, object objValue, ParameterDirection direction, SqlDbType dbType)
        {
            SqlParameter parameter = (SqlParameter)DBFactory.GetParameter();
            parameter.SqlDbType = dbType;
            parameter.Value = objValue;
            parameter.ParameterName = paramName;

            if ((parameter.Direction == ParameterDirection.InputOutput) && (parameter.Value == null))
            {
                parameter.Value = DBNull.Value;
            }

            if (this._IDbCommand.Parameters != null)
                this._IDbCommand.Parameters.Add(parameter);
        }

        public void AddParameter(string paramName, object objValue, ParameterDirection direction, DbType dbType)
        {
            IDataParameter parameter = DBFactory.GetParameter(this._DataProvider);
            parameter.ParameterName = paramName;
            parameter.Direction = direction;
            parameter.DbType = dbType;

            if ((parameter.Direction == ParameterDirection.InputOutput) && (parameter.Value == null))
            {
                parameter.Value = DBNull.Value;
            }

            if (this._IDbCommand.Parameters != null)
                this._IDbCommand.Parameters.Add(parameter);
        }

        /// <summary>
        /// begin transaction
        /// if using this function, please end with CommitTransaction function
        /// </summary>
        public void BeginTransaction()
        {
            this._Disposed = false;
            Open();
            if (this._IDbTransaction == null)
                this._IDbTransaction = Connection.BeginTransaction();
            this._IDbCommand.Transaction = _IDbTransaction;

        }

        /// <summary>
        /// Commit current transaction
        /// if using this function, please use BeginTransaction function
        /// </summary>
        public void CommitTransaction()
        {


            if (this._IDbTransaction != null)
                this._IDbTransaction.Commit();

            Close();

            Dispose();

        }

        /// <summary>
        /// get and set current command type
        /// </summary>
        public CommandType CommandType
        {
            get
            {
                return _IDbCommand.CommandType;
            }
            set
            {
                this._IDbCommand.CommandType = value;
            }
        }

        /// <summary>
        /// get and set Command Text (Query)
        /// </summary>
        public string CommandText
        {
            get
            {
                return this._IDbCommand.CommandText;
            }
            set
            {
                this._IDbCommand.CommandText = value;
            }
        }

        /// <summary>
        /// Get current data adapter
        /// </summary>
        public IDbDataAdapter DataAdapter
        {
            get
            {
                IDbDataAdapter dataAdapter = DBFactory.GetDataAdapter(this._DataProvider);
                dataAdapter.SelectCommand = _IDbCommand;
                return dataAdapter;
            }
        }

        /// <summary>
        /// Roll back current transaction
        /// </summary>
        public void RollbackTransaction()
        {
            if (this._IDbTransaction != null)
                this._IDbTransaction.Rollback();

            Close();
            Dispose();
        }

        private bool _Disposed = true;
        public bool Disposed
        {
            get
            {
                return _Disposed;
            }
        }
    }
}
