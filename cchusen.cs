using System.Data;
using System.Collections;

namespace chusenbt
{
    class cchusen
    {
        DataAccess m_da;
        string m_idh;

        Hashtable ht_all_tosen_username = new Hashtable();
                                                          
        DataTable dt_allSU;
        DataTable dt_SU;
        public cchusen(DataAccess da,string idh)
        {
            m_da  = da;
            m_idh = idh;
        }
        
        public void chusen2()
        {
            DataTable dt_allshohin = getallshohin(m_da, m_idh);
            
            for (int i = 0; i < dt_allshohin.Rows.Count; i++)
            {
                if (dt_SU != null)
                {
                    dt_SU.Clear();
                }

                string shohin_id = dt_allshohin.Rows[i]["id"].ToString();
                DataRow dr = dt_allshohin.Rows[i];
                chusenshori1(shohin_id,dr);
            }
        }
        private void chusenshori1(string shohin_id,DataRow dr)
        {
            DataTable dt_alluser = getalluser(shohin_id);
            int tosenwaku=0;
            int obo_user_num=0;
            if(dt_alluser != null)
            {
                tosenwaku = int.Parse(dr["当選数"].ToString());
                obo_user_num = dt_alluser.Rows.Count;
            }

            if(tosenwaku >= obo_user_num)
            {
                alltosen(dt_alluser, obo_user_num);
                return;
            }
            else if(tosenwaku < obo_user_num) 
            {
                DataTable dt = del_datatable(dt_alluser);
                if(dt.Rows.Count > 0) 
                {                     
                    if(tosenwaku >= dt_alluser.Rows.Count)
                    {   
                        alltosen(dt_alluser, dt_alluser.Rows.Count);
                        return;
                    }
                    
                    if (tosenwaku >= dt.Rows.Count)
                    {
                        alltosen(dt, dt.Rows.Count);
                        if (tosenwaku > dt.Rows.Count)
                        {
                            tosen2(dt_SU, tosenwaku - dt.Rows.Count);
                        }
                        return;
                    }
                    if (tosenwaku < dt.Rows.Count) 
                    {
                        alltosen(dt, tosenwaku);
                        return;
                    }
                }
                else 
                {
                    tosen2(dt_SU, tosenwaku - dt.Rows.Count);
                    return;
                }
            }
        }


        void alltosen(DataTable dt,int tosenwaku)
        {
            string inid = "";
            for (int i= 0;i< tosenwaku;i++)
            {
                if (dt_SU == null)
                {
                    dt_SU = new DataTable();
                    dt_SU = dt.Clone();
                }
                if (dt_allSU == null)
                {
                    dt_allSU = new DataTable();
                    dt_allSU = dt.Clone();
                }
                if (false == ht_all_tosen_username.ContainsValue(dt.Rows[i]["username"].ToString()))
                {
                    ht_all_tosen_username.Add(dt.Rows[i]["username"].ToString(), dt.Rows[i]["username"].ToString());
                }

                dt_allSU.ImportRow(dt.Rows[i]);
                
                dt_SU.ImportRow(dt.Rows[i]);
                
                inid += "'" + dt.Rows[i]["id"].ToString() + "'";
                inid += ",";
            }
            if (inid.Length > 0)
            {
                inid = inid.Substring(0, inid.Length - 1);

                string s = "";
                s += " update dbo.chusenuser set tosen = 1 where id in(" + inid + ") ";

                m_da.ExecuteSQL(s);
            }
        }
        void tosen2(DataTable dt, int tosenwaku)
        {
            string inid = "";
            for (int i = 0; i < tosenwaku; i++)
            {
                inid += "'" + dt.Rows[i]["id"].ToString() + "'";
                inid += ",";
            }

            inid = inid.Substring(0, inid.Length - 1);

            string s = "";
            s += " update dbo.chusenuser set tosen = 1 where id in(" + inid + ") ";

            m_da.ExecuteSQL(s);
        }

        private DataTable del_datatable(DataTable dt_alluser)
        {
            DataTable dt= new DataTable();
            dt = dt_alluser.Copy(); 
            int i=0;
            do
            {
                if(dt.Rows.Count <= i)
                {
                    break;
                }
                if (true == ht_all_tosen_username.ContainsValue(dt.Rows[i]["username"].ToString()))
                {
                    if (dt_allSU == null)
                    {
                        dt_allSU = new DataTable();
                        dt_allSU = dt.Clone();
                    }
                    if (dt_SU == null)
                    {
                        dt_SU = new DataTable();
                        dt_SU = dt.Clone();
                    }
                    
                    dt_SU.ImportRow(dt.Rows[i]);
                    
                    dt.Rows.Remove(dt.Rows[i]);
                    
                }
                else { i++; }
                
            } while (dt.Rows.Count > i);
            
            return dt;
        }


        /// <summary>
        /// 対処抽選内の全商品一覧
        /// </summary>
        /// <returns></returns>
        private DataTable getallshohin(DataAccess da, string idh)
        {
            DataTable dt = new DataTable();

            string s = "";
            s += " select * from dbo.chusend t where t.chusenh_id = '" + idh + "'";
            dt = da.Select(s);

            return dt;
        }
        /// <summary>
        /// 一商品の応募ユーザー一覧
        /// </summary>
        /// <param name="da"></param>
        /// <param name="idh"></param>
        /// <returns></returns>
        private DataTable getalluser(string shohin_id)
        {
            string idd = shohin_id; 
            string s = "";
            s += "   select *                                 ";
            s += "     from dbo.chusenuser t                  ";
            s += "    where t.chusend_id in ('" + idd + "')   ";
            s += " order by newid()                           ";

            DataTable dt = m_da.Select(s);
            
            return dt;
        }
        private void getalluser_init()
        {

            string s = "";
            s += "   select top (1) *                         ";
            s += "     from dbo.chusenuser t                  ";
            
            dt_allSU = m_da.Select(s);
            dt_SU    = m_da.Select(s);

            dt_allSU.Clear();
            dt_SU.Clear();
        }
    }
}
