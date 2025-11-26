using Dapper;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Order.App_Code
{
    public class Oracle_Repo
    {

        /// <summary>
        /// 通用的 Execute 方法，執行非查詢 SQL（Insert/Update/Delete/Merge）
        /// </summary>
        public bool ExecuteNonQuery(string sql, string connStr, object objParms = null)
        {
            try
            {
                using (var conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    using (var tran = conn.BeginTransaction())
                    {
                        int affectedRows = conn.Execute(sql, objParms, tran);
                        tran.Commit();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                BasePage mail = new BasePage();
                mail.SendErrorEmail("訂餐系統錯誤", ex);
                return false;
            }
        }

        /// <summary>
        /// 通用的查詢方法，回傳資料為 DataTable
        /// </summary>
        public DataTable ExecuteQuery(string sql, string connStr, object objParms = null)
        {
            try
            {
                using (var conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    using (var reader = conn.ExecuteReader(sql, objParms))
                    {
                        var dt = new DataTable();
                        dt.Load(reader);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ExecuteQuery(): " + ex.Message);
                Console.WriteLine("ExecuteQuery(): " + ex.StackTrace);
                return null;
            }
        }

        /// <summary>
        /// 通用的查詢方法，回傳資料為一筆結果
        /// </summary>
        public string ExecuteQueryOne(string sql, string connStr, object objParms = null)
        {
            try
            {
                using (var conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    var result = conn.ExecuteScalar(sql, objParms);
                    if (result != null)
                    {
                        return result.ToString();
                    }
                    else
                    {
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ExecuteQuery(): " + ex.Message);
                Console.WriteLine("ExecuteQuery(): " + ex.StackTrace);
                return null;
            }
        }


        /// <summary>
        /// 泛型查詢方法，回傳 List<T>
        /// </summary>
        public List<T> QueryList<T>(string sql, string connStr, object objParms = null)
        {
            try
            {
                using (var conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    return conn.Query<T>(sql, objParms).ToList();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("QueryList(): " + ex.Message);
                Console.WriteLine("QueryList(): " + ex.StackTrace);
                return new List<T>();
            }
        }
    }
}