namespace chusenbt
{
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Odbc;
    using System.Data.SqlClient;

    /// <summary>
    /// DataAccess の概要の説明です
    /// </summary>

    public class DataAccess : IDisposable
    {
        private OdbcConnection _con = null;
        private OdbcTransaction _trn = null;
        private SqlConnection cn = null;

        public DataAccess()
        {
        }

        public void Connect2()
        {
            Connect(
                GetSetting("Chusen2Dsn", "dsnchusen2"),
                GetSetting("Chusen2User", ""),
                GetSetting("Chusen2Password", ""));
        }
        public void Connect()
        {
            Connect(
                GetSetting("ChusenDsn", "dsnchusen"),
                GetSetting("ChusenUser", ""),
                GetSetting("ChusenPassword", ""));
        }

        private static string GetSetting(string key, string defaultValue)
        {
            string value = ConfigurationManager.AppSettings[key];
            return string.IsNullOrEmpty(value) ? defaultValue : value;
        }
        /// <summary>
        /// データベース接続：ODBC利用
        /// </summary>
        /// <param name="strDsn">ODBCデータソース名称</param>
        /// <param name="uid">ユーザーID</param>
        /// <param name="pwd">パスワード</param>
        public void Connect(String strDsn, String uid, String pwd)
        {
            String strConnectionString = "";
            strConnectionString += "Dsn=" + strDsn + ";";

            if (uid.Length == 0)
            {
                strConnectionString += "Trusted_Connection=yes;";
            }
            else
            {
                strConnectionString += "uid=" + uid + ";";
                strConnectionString += "pwd=" + pwd + ";";
            }

            String strConnection;
            strConnection = strConnectionString;
            try
            {
                _con = new OdbcConnection(strConnection);
                _con.Open();
            }
            catch (Exception ex)
            {
                throw new Exception("Connect Error:" + ex.Message, ex);
            }
        }
        public OdbcConnection cn2(String strDsn = null, String uid = null, String pwd = null)
        {
            strDsn = strDsn ?? GetSetting("Cn2Dsn", "dsnchusen");
            uid = uid ?? GetSetting("Cn2User", "");
            pwd = pwd ?? GetSetting("Cn2Password", "");

            String strConnectionString = "";
            strConnectionString += "Dsn=" + strDsn + ";";

            if (uid.Length == 0)
            {
                strConnectionString += "Trusted_Connection=yes;";
            }
            else
            {
                strConnectionString += "uid=" + uid + ";";
                strConnectionString += "pwd=" + pwd + ";";
            }

            String strConnection;
            strConnection = strConnectionString;
            try
            {
                //_con = new OdbcConnection(strConnection);
                _con = new OdbcConnection(strConnection);
                return _con;

                //_con.Open();
            }
            catch (Exception ex)
            {
                throw new Exception("Connect Error:" + ex.Message, ex);
            }
        }
        /// <summary>
        /// データベース切断
        /// </summary>
        public void DisConnect()
        {
            try
            {
                if (_con == null)
                {
                }
                else if (_con.State != ConnectionState.Closed)
                {
                    _con.Close();
                    _con.Dispose();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("DataAccess.DisConnect Error:" + ex.Message, ex);
            }
        }

        /// <summary>
        /// トランザクション開始
        /// </summary>
        public void BeginTransaction()
        {
            try
            {
                _trn = _con.BeginTransaction();
            }
            catch (Exception ex)
            {
                throw new Exception("DataAccess.BeginTransaction Error:" + ex.Message, ex);
            }
        }

        /// <summary>
        /// トランザクションコミット
        /// </summary>
        public void Commit()
        {
            try
            {
                _trn.Commit();
            }
            catch (Exception ex)
            {
                throw new Exception("DataAccess.Commit Error:" + ex.Message, ex);
            }
        }

        /// <summary>
        /// トランザクションロールバック
        /// </summary>
        public void Rollback()
        {
            try
            {
                _trn.Rollback();
            }
            catch (Exception ex)
            {
                throw new Exception("DataAccess.Rollback Error:" + ex.Message, ex);
            }
        }

        /// <summary>
        /// データベースからデータを取得する
        /// </summary>
        /// <param name="strSql">発行するSQL</param>
        /// <returns></returns>
        public DataTable Select(String strSql)
        {
            OdbcCommand cmd;
            OdbcDataAdapter adapter;
            DataTable dt = new DataTable();

            try
            {
                if (_trn != null)
                {
                    cmd = new OdbcCommand(strSql, _con, _trn);
                }
                else
                {
                    cmd = new OdbcCommand(strSql, _con);
                }

                cmd.CommandTimeout = 1200;

                adapter = new OdbcDataAdapter(cmd);
                adapter.Fill(dt);
                adapter.Dispose();

                cmd.Dispose();
            }
            catch (Exception ex)
            {
                throw new Exception("DataAccess.Select Error:" + ex.Message, ex);
            }

            return dt;
        }

        /// <summary>
        /// SQL実行
        /// </summary>
        /// <param name="strSql"></param>
        /// <returns></returns>
        public int ExecuteSQL(String strSql)
        {
            int intResult;
            intResult = 0;

            try
            {
                OdbcCommand cmd;
                cmd = new OdbcCommand(strSql, _con, _trn);
                cmd.CommandTimeout = 0;

                intResult = cmd.ExecuteNonQuery();

                cmd.Dispose();

                //ログ書き込み
              //  FileIO.AppendSystemLogFile(strSql + System.Environment.NewLine + intResult.ToString() + "件処理しました。");

            }
            catch (Exception ex)
            {
                //ログ書き込み
             //   FileIO.AppendSystemLogFile(strSql + System.Environment.NewLine + ex.Message);
                throw new Exception("DataAccess.ExecuteSQL Error:" + ex.Message, ex);
            }

            return intResult;
        }

        /// <summary>
        /// リソース破棄
        /// </summary>
        public void Dispose()
        {
            DisConnect();
        }

    }

}
