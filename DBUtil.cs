using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DataAccessLayer
{
    public class DBUtil
    {
        /// <summary>
        /// ExecuteNonQuery
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public static int ExecuteNonQuery(IDBHelper context)
        {
            int returnValue = -1;
            try
            {
                context.Open();
                returnValue = context.Command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                //log here
                throw ex;
            }
            finally
            {
                context.Clear();
                if (context.Disposed)
                {
                    context.Close();
                    context.Dispose();
                }
            }

            return returnValue;
        }

        /// <summary>
        /// ExecuteScalar
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public static object ExecuteScalar(IDBHelper context)
        {
            object returnValue = null;
            try
            {
                context.Open();
                returnValue = context.Command.ExecuteScalar();
            }
            catch (Exception ex)
            {
                //log here
                throw ex;
            }
            finally
            {
                context.Clear();
                if (context.Disposed)
                {
                    context.Close();
                    context.Dispose();
                }
            }

            return returnValue;
        }

        /// <summary>
        /// ExecuteDataSet
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public static DataSet ExecuteDataSet(IDBHelper context)
        {
            DataSet dataSet = new DataSet();
            try
            {
                context.Open();
                context.DataAdapter.Fill(dataSet);
            }
            catch (Exception ex)
            {
                // log here
                throw ex;
            }
            finally
            {
                context.Clear();
                if (context.Disposed)
                {
                    context.Close();
                    context.Dispose();
                }
            }

            return dataSet;
        }

        /// <summary>
        /// ExecuteReader
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        //private static IDataReader ExecuteReader(IDBHelper context)
        //{
        //    //IDataReader reader = null;
        //    try
        //    {
        //        context.Open();
        //        return context.Command.ExecuteReader();
        //    }
        //    catch (Exception ex)
        //    {
        //        //log here
        //        throw ex;
        //    }
        //    //finally
        //    //{
        //    //    context.Clear();
        //    //    if (context.Disposed)
        //    //    {
        //    //        context.Close();
        //    //        context.Dispose();
        //    //    }
        //    //}

        //    //return reader;
        //}

        /// <summary>
        /// ExecuteMapper
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        /// <returns></returns>
        public static List<T> ExecuteMapper<T>(IDBHelper context, IDataMapper<T> mapper)
        {
            List<T> list = new List<T>();
            try
            {
                context.Open();
                IDataReader reader = context.Command.ExecuteReader();
                while (reader.Read())
                    list.Add(mapper.Map(reader));
                reader.Close();
            }
            catch (Exception ex)
            {
                //log here
                throw ex;
            }
            finally
            {
                context.Clear();
                if (context.Disposed)
                {
                    context.Close();
                    context.Dispose();
                }
            }

            return list;
        }

        #region Custom
        public static List<T> ExecuteMapper<T>(IDBHelper context, IDataMapper<T> mapper, out int totalRecord)
        {
            List<T> list = new List<T>();
            totalRecord = 0;
            try
            {
                context.Open();
                IDataReader reader = context.Command.ExecuteReader();
                while (reader.Read())
                    list.Add(mapper.Map(reader));
                reader.Close();
                foreach (IDataParameter idp in context.Command.Parameters)
                {                    
                    if (idp.Direction == ParameterDirection.Output)
                    {                        
                        totalRecord = idp.Value == null ? 0 : Convert.ToInt32(idp.Value);
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                //log here
                throw ex;
            }
            finally
            {
                context.Clear();
                if (context.Disposed)
                {
                    context.Close();
                    context.Dispose();
                }
            }

            return list;
        }
        #endregion
    }
}
