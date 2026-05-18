using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Data;
using System.Collections;
using System.IO;

namespace chusenbt
{
    class cexe
    {
        Hashtable allemail = new Hashtable();
        DataTable dth;
        string ids = "";
        public bool startmain()
        {
            Log("start");
            try
            {
                if (false == chusenstart())
                {
                    Log("no target");
                    return false;
                }
                else
                {
                    sendmail();
                    Log("end success ids=" + ids);
                    return true;
                }
            }
            catch (Exception e)
            {
                Log("startmain error: " + e.ToString());
                return false;
            }
        }
        public bool chusenstart()
        {
            ids = "";
            string sh = " select id from dbo.chusenh t where 0 < DATEDIFF(d, t.抽選日 ,GETDATE()) and t.終了 = 0 ";
            DataAccess da = null;

            try
            {
                da = new DataAccess();
                da.Connect();

                dth=da.Select(sh);
                Log("target count=" + dth.Rows.Count.ToString());
                if (dth.Rows.Count == 0)
                {
                    return false;
                }
                else
                {
                    
                    for (int i = 0; i < dth.Rows.Count; i++)
                    {
                        string idh = dth.Rows[i]["id"].ToString();
                        Log("process id=" + idh);
                        ids += idh + ",";
                        //count分処理を実施する。
                        //chusen1(da, idh);
                        cchusen ch = new cchusen(da,idh);
                        ch.chusen2();
                        
                    }
                    ids = ids.Substring(0, ids.Length - 1);
                    string sup = " update dbo.chusenh set 終了 = 1,[抽選実施日]=GETDATE() where id in(" + ids + ")";

                    da.ExecuteSQL(sup);
                    Log("updated chusenh ids=" + ids);

                }
            }
            catch (Exception e)
            {
                Log("chusenstart error: " + e.ToString());
                return false;
            }
            finally
            {
                if (da != null) da.DisConnect();
            }
            return true;
            
        }

        private void Log(string message)
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "chusenbt.log");
                string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + message;
                File.AppendAllText(path, line + Environment.NewLine, Encoding.UTF8);
            }
            catch
            {
            }
        }

        public void chusen1(DataAccess da, string idh)
        {
            try {

                string s = "";
                s += " select * from dbo.chusend t where t.chusenh_id = '" + idh + "'";
                DataTable dtd2 = da.Select(s);
                
                int i_d = 0;
                Hashtable ht_del_id = new Hashtable();
                Hashtable ht_del_name = new Hashtable();
                do
                {
                    string idd = dtd2.Rows[i_d]["id"].ToString();
                    string suu = "";
                    suu += " select * from dbo.chusenuser t where t.chusend_id in ('" + idd + "') order by newid() ";
                    DataTable dtuu = da.Select(suu);
                    int ucnt = dtuu.Rows.Count;      
                    int tosennum = int.Parse(dtd2.Rows[i_d]["当選数"].ToString());
                    
                    Hashtable ht_tosensya_id = new Hashtable();
                    if (ucnt <= tosennum)
                    {
                        for (int ii = 0; ii < dtuu.Rows.Count; ii++)
                        {
                            string cid = dtuu.Rows[ii]["id"].ToString();
                            ht_tosensya_id.Add(cid, cid);
                            if (!ht_del_id.ContainsValue(cid))
                            {
                                ht_del_id.Add(cid, cid);
                            }
                            string cname = dtuu.Rows[ii]["username"].ToString();
                            if (!ht_del_name.ContainsValue(cname))
                            {
                                ht_del_name.Add(cname, cname);
                            }
                        }
                        if (ht_tosensya_id.Count > 0) {
                            alltosen(da, ht_tosensya_id);
                        }
                    }
                    else
                    {
                        int icnt = 0;
                        icnt = taisyosyaitiran2(dtuu, ht_del_name);
                        if (tosennum >= ucnt - icnt)
                        {
                            for (int ii = 0; ii < dtuu.Rows.Count; ii++)
                            {
                                string cid = dtuu.Rows[ii]["id"].ToString();
                                string cname = dtuu.Rows[ii]["username"].ToString();

                                for (int iii = 0; iii < dtuu.Rows.Count; iii++)
                                {
                                    if (ht_del_name.ContainsValue(cname))
                                    {
                                        ht_tosensya_id.Add(cid, cid);
                                    }
                                }

                                if (!ht_del_id.ContainsValue(cid))
                                {
                                    ht_del_id.Add(cid, cid);
                                }
                                if (!ht_del_name.ContainsValue(cname))
                                {
                                    ht_del_name.Add(cname, cname);
                                }
                            }
                            alltosen(da, ht_tosensya_id);
                        }
                        else if (tosennum < ucnt - icnt)
                        {
                            int cnt1 = 0;
                            for (int ii = 0; ii < dtuu.Rows.Count; ii++) {
                                string cid = dtuu.Rows[ii]["id"].ToString();
                                string cname = dtuu.Rows[ii]["username"].ToString();
                                if (ht_del_name.ContainsValue(cname))
                                {
                                    if(ii+1 == dtuu.Rows.Count)
                                    {
                                        int ll = tosennum - ht_tosensya_id.Count;
                                        for(int ss=0;ss < ll; ss++)
                                        {
                                            for (int sss = 0; sss < ht_tosensya_id.Count; sss++)
                                            {
                                                string cid2 = dtuu.Rows[sss]["id"].ToString();
                                                if (!ht_tosensya_id.ContainsValue(cid2))
                                                {
                                                    ht_tosensya_id.Add(cid2, cid2);
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                    continue;
                                }
                                else
                                {
                                    if (tosennum <= cnt1)
                                    {
                                        break;
                                    }
                                    ht_tosensya_id.Add(cid, cid);

                                    foreach (DictionaryEntry did in ht_tosensya_id) {
                                        string sid = did.Value.ToString();
                                        if (!ht_del_id.ContainsValue(sid)) {
                                            ht_del_id.Add(sid, sid);
                                        }
                                    }
                                    if (!ht_del_name.ContainsValue(cname))
                                    {
                                        ht_del_name.Add(cname,cname);
                                    }


                                    cnt1++;
                                }
                            }
                            
                            settosen(da, ht_tosensya_id);
                        }
                    }

                    i_d++;

                } while (i_d <= dtd2.Rows.Count - 1);
            }
            catch(Exception e)
            {

            }

        }
        /// <summary>
        /// 他の商品で当選した人を除いた意人数
        /// </summary>
        int taisyosyaitiran2(DataTable dtuu, Hashtable ht_del_name)
        {
            int s = 0;
            
            for (int i = 0; i < dtuu.Rows.Count; i++)
            {
                string sid = dtuu.Rows[i]["username"].ToString();
                if (ht_del_name.ContainsValue(sid))
                {
                    s++;
                }
            }

            return s;
        }
        /// <summary>
        /// 他の商品で当選した人を除いた意人数
        /// </summary>
        int taisyosyaitiran(DataTable dtuu, Hashtable ht_del_id)
        {
            int s=0;
            
            for(int i=0;i<dtuu.Rows.Count;i++)
            {
                string sid = dtuu.Rows[i]["id"].ToString();
                if (ht_del_id.ContainsValue(sid))
                {
                    s++;
                }
            }

            return s;
        }
        void alltosen(DataAccess da, Hashtable htid)
        {
            string inid = "";
            foreach (DictionaryEntry did in htid)
            {
                inid += "'" + did.Value.ToString() + "'";
                inid += ",";

            }

            inid = inid.Substring(0, inid.Length - 1);

            string s = "";
            s += " update dbo.chusenuser set tosen = 1 where id in(" + inid + ") ";

            da.ExecuteSQL(s);
        }
        void settosen(DataAccess da,Hashtable htid)
        {
            string inid = "";
            foreach (DictionaryEntry did in htid)
            {
                inid += "'" + did.Value.ToString() + "'";
                inid += ",";
            }

            inid = inid.Substring(0, inid.Length - 1);

            string s = "";
            s += " update dbo.chusenuser set tosen = 1 where id in(" + inid +") ";

            da.ExecuteSQL(s);

        }

        /// <summary>
        ///  対象ユーザーにメール送信
        /// </summary>
        public void sendmail()
        {
            //対応募者
            DataTable userMailTargets = tosensyaitiranemail();
            Log("send user mail count=" + userMailTargets.Rows.Count.ToString());

            SendMsg(userMailTargets, "応募された抽選が実施されました。", true, "抽選結果のお知らせ");

            //対管理者
            DataTable adminMailTargets = adminuseremail();
            Log("send admin mail count=" + adminMailTargets.Rows.Count.ToString());
            SendMsg(adminMailTargets, "抽選が実施されました。", false, "【管理者通知】抽選が実施されました。");
        }

        private void SendMsg(DataTable dt, string bodyMessage, Boolean isUser, string subject)
        {

            System.Collections.ArrayList mails = new System.Collections.ArrayList();
            int i = 0;

            try
            {
                while (i < dt.Rows.Count)
                {
                    SmtpClient smtpClient = new SmtpClient();
                    MailMessage msg = new MailMessage();
                    msg.IsBodyHtml = true;
                    msg.From = new System.Net.Mail.MailAddress("no-reply@sourcenext.com");

                    msg.To.Add(new System.Net.Mail.MailAddress(dt.Rows[i]["email"].ToString()));

                    msg.SubjectEncoding = Encoding.UTF8;
                    msg.Subject = subject;
                    msg.BodyEncoding = Encoding.UTF8;
                    msg.Body += "<div>" + bodyMessage + "</div><br />";
                    string cname = "";
                    string cday = "";
                    string csetume = "";

                    //ユーザー(応募者)には応募した抽選の内容を表示
                    //管理者には抽選が行われた旨のみ表示(抽選の内容は非表示)
                    if (isUser)
                    {

                        msg.Body += "   <table width='600px' border='1' style='border:solid thin gainsboro'>";
                        msg.Body += "       <tr><td width='20%'>抽選締切日</td>";
                        msg.Body += "       <td width='80%'>抽選名</td>";
                        //msg.Body += "       <td width='40%'>説明</td>";
                        msg.Body += "       </tr>";
                        do
                        {
                            cname = dt.Rows[i]["抽選名"].ToString();
                            cday = dt.Rows[i]["抽選日"].ToString().Substring(0, 10).Replace("-", "/");
                            csetume = dt.Rows[i]["説明"].ToString();

                            msg.Body += "<tr>";
                            msg.Body += "<td>" + cday + "</td>";
                            msg.Body += "<td>" + cname + "</td>";
                            //msg.Body += "<td>" + csetume + "</td>";
                            msg.Body += "</tr>";

                            if (i == dt.Rows.Count - 1)
                            {
                                i++;
                                break;
                            }
                            else
                            {
                                if (dt.Rows[i]["email"].ToString() != dt.Rows[i + 1]["email"].ToString())
                                {
                                    i++;
                                    break;
                                }
                                else
                                {
                                    i++;
                                }
                            }

                        } while (true);


                        msg.Body += "   </table><br /><br />";
                    }
                    else
                    {

                        i++;
                    }

                    msg.Body += "詳細は、抽選システムよりご確認ください。<br />";
                    msg.Body += "http://mercury/lottery/chusen.aspx" + Environment.NewLine;

                    mails.Add(msg);

                    smtpClient.Host = "mail-smtp.sourcenext.com";
                    smtpClient.Port = 25;
                    smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;

                    smtpClient.Send(msg);
                    msg.Dispose();
                    smtpClient = null;
                    msg = null;
                }
            }
            catch (Exception e)
            {
                Log("send mail error: " + e.ToString());
            }
        }


        private DataTable adminuseremail()
        {
            string s = "select email from adminuser where flg = 1";

            DataAccess da = null;

            try
            {
                da = new DataAccess();
                da.Connect();
                dth = da.Select(s);
                return dth;
            }
            finally
            {
                if (da !=null)
                {
                    da.DisConnect();
                }
                
            }
        }

        public DataTable tosensyaitiranemail()
        {
            string s = "";

            s += " with cte_allbase as (                                                       " + Environment.NewLine;
            s += "       select tt.*,tt3.抽選名,tt3.id hid,tt3.抽選日,tt3.説明                 " + Environment.NewLine;
            s += "         from dbo.chusenuser tt                                              " + Environment.NewLine;
            s += "    left join dbo.chusend tt2                                                " + Environment.NewLine;
            s += "           on tt2.id = tt.chusend_id                                         " + Environment.NewLine;
            s += "    left join dbo.chusenh tt3                                                " + Environment.NewLine;
            s += "           on tt3.id = tt2.chusenh_id                                        " + Environment.NewLine;
            s += "        where exists ( select *                                              " + Environment.NewLine;
            s += "                        from dbo.chusend ss                                  " + Environment.NewLine;
            s += "                       where ss.id = tt.chusend_id                           " + Environment.NewLine;
            s += "                         and ss.chusenh_id in (" + this.ids + ")             " + Environment.NewLine;
            s += "                     )                                                       " + Environment.NewLine;
            s += " )                                                                           " + Environment.NewLine;
            s += " select email,抽選名,hid,username,抽選日,説明 from cte_allbase               " + Environment.NewLine;
            s += " group by username,email,hid,抽選名,抽選日,説明                              " + Environment.NewLine;
            s += " order by username,抽選日 desc                                               " + Environment.NewLine;

            DataAccess da = null;

            try
            {
                da = new DataAccess();
                da.Connect();
                dth = da.Select(s);
                return dth;
            }
            finally
            {
                da.DisConnect();
            }
        }
    }
}
