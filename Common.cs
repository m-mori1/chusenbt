using System;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Odbc;
using System.DirectoryServices;
using System.Web;
//using System.Web.UI;
//using System.Web.UI.WebControls;
using System.Text.RegularExpressions;


/// <summary>
/// DataAccess の概要の説明です
/// </summary>
public class Common
{

    /// <summary>サーバ名</summary>
    public static readonly String SERVER_NAME =
        ConfigurationManager.AppSettings["ShuffleLunchServerName"] ?? "http://YOUR_SERVER/ShuffleLunch/";
    //public const String SERVER_NAME = "http://localhost:55395/ShuffleLunch/";

    public const int CNT_IN_GROUP = 4;

    // 人事用メニューを表示できるユーザリスト
    public static String[] SUPER_USERS = { "佐々木美代", "桶千恵美", "渡久地美理", "佐々木健介", "Administrator" };

    public static DataTable A, B, C, D, E; //
    public static int id1, id2; //swapid
    public static int groupno;  //作成中のgroupno=i+1
    public static DataTable Ds; // groupNO = 0 の時のswap対象レコード
    #region ユーザー名整形処理

    public static String GetUserName(String userName)
    {
        // ユーザー名取得
        String[] tmpStrList = userName.Split('\\');
        if (tmpStrList.Length == 1)
            userName = tmpStrList[0];
        else if (tmpStrList.Length == 2)
            userName = tmpStrList[1];
        //userName = "Administrator";
        DirectoryEntry de = new DirectoryEntry("LDAP://OU=Root,DC=sourcenext,DC=com");
        DirectorySearcher ds = new DirectorySearcher(de);

        ds.Filter = string.Format("(&(objectClass=user)(sAMAccountName={0}))", userName);

        foreach (SearchResult sr in ds.FindAll())
        {
            userName = sr.GetDirectoryEntry().Properties["name"].Value.ToString();
            //sr.GetDirectoryEntry().Properties["mail"].Value.ToString();
            break;
        }

        return userName;
    }

    #endregion

    #region ユーザー名整形処理

    public static String GetEmail(String userName)
    {
        // ユーザー名取得
        String email = "";

        // ユーザー名取得
        String[] tmpStrList = userName.Split('\\');
        if (tmpStrList.Length == 1)
            userName = tmpStrList[0];
        else if (tmpStrList.Length == 2)
            userName = tmpStrList[1];
        //userName = "Administrator";
        DirectoryEntry de = new DirectoryEntry("LDAP://OU=Root,DC=sourcenext,DC=com");
        DirectorySearcher ds = new DirectorySearcher(de);

        ds.Filter = string.Format("(&(objectClass=user)(sAMAccountName={0}))", userName);

        foreach (SearchResult sr in ds.FindAll())
        {
            email = sr.GetDirectoryEntry().Properties["mail"].Value.ToString();
            break;
        }

        return email;
    }

    #endregion

    #region URLリンク処理

    public static String UrlLink(String text)
    {
        Regex r;
        Match url;

        String retText = "";

        // 改行コードで分割
        String[] textList = text.Split('\n');

        // 改行ごとに処理
        foreach (String tmpText in textList)
        {
            String replaceText = tmpText;
            int idx = 0;
            while (true)
            {
                // URLの正規表現
                r = new Regex(@"https?://[\w/:%#\$&\?\(\)~\.=\+\-]+", RegexOptions.IgnoreCase);
                url = r.Match(tmpText.Substring(idx));
                
                // マッチしたら<a>タグを付与
                if (url.Value.Length > 0)
                {
                    replaceText = tmpText.Replace(
                        url.Value, "<a href='" + url.Value + "' target='blank'>" +
                        url.Value + "</a>");

                    idx = tmpText.IndexOf(url.Value) + 1;
                    if (idx >= tmpText.Length)
                    {
                        // indexがテキストの長さを超えた場合終了
                        break;
                    }
                }
                else
                {
                    break;
                }
            }

            // 返却用の文字列に追加
            retText = retText + replaceText + "\n";
        }

        // 最後の改行を削除
        retText = retText.Substring(0, retText.Length - "\n".Length);

        return retText;
    }

    #endregion

    #region シャッフルランチ抽選処理
    //public static Boolean MakeShuffle2(DataAccessOdbc da)
    //{

    //    int i=0,ii = 0,cnt1=0;
    //    int imod = 0;
    //    int t5cnt = 0; //5teamのときのカウント

    //    String s = "";
    //    s = " select count(*) from dbo.tmpt t where  t.name <> '' and t.TeamName <> '' ";  //Sql.ShuffleLunch.ShuffleInfo.insertCSV(prequoterDt.Rows[0][0].ToString());
    //    da.SetSqlDescription(s);
    //    DataTable tcnt = da.Select();
    //    ii = (int)tcnt.Rows[0][0];
    //    imod = ii % 4;
    //    cnt1 = ii / 4;

    //    for (i = 0; i < cnt1; i++) {
    //        A = B = C = D = E = Ds=null;

    //        //1.1.1. チーム人数の多い順に、また選択されていない一人をランダムに選択する。A
    //        da.SetSqlDescription(Sql.ShuffleLunch.ShuffleInfo.getA());
    //        //DataTable
    //            A = da.Select(); if (A.Rows.Count > 0) System.Diagnostics.Debug.WriteLine("A:" + A.Rows[0]["name"].ToString());

    //        //1.1.2.  チーム人数の多い順にで、Aさんと違うチーム かつ、前回Aさんと違うグループ の一人。B
    //        da.SetSqlDescription(Sql.ShuffleLunch.ShuffleInfo.getB(A));
    //        //DataTable 
    //            B = da.Select();                 if (B.Rows.Count > 0) System.Diagnostics.Debug.WriteLine("B:" + B.Rows[0]["name"].ToString());
    //        if (B.Rows.Count == 0)
    //        {
    //            //swaprs(da, A,i+1);
    //            swaprs2(da, A, i + 1);
    //            da.SetSqlDescription(Sql.ShuffleLunch.ShuffleInfo.getB(A));
    //            B = da.Select(); if (B.Rows.Count > 0) System.Diagnostics.Debug.WriteLine("B2ok:" + B.Rows[0]["name"].ToString());
    //            if (B.Rows.Count == 0)
    //            {
    //                da.SetSqlDescription(Sql.ShuffleLunch.ShuffleInfo.getB2(A));// getB2
    //                B = da.Select();
    //            }
    //        }
    //        //1.1.3.チーム人数の多い順にで、A,Bさんと違うチーム かつ、前回AさんBさんと違うグループの一人。C
    //        da.SetSqlDescription(Sql.ShuffleLunch.ShuffleInfo.getC(A, B));
    //        //DataTable 
    //            C = da.Select();                 if (C.Rows.Count > 0) System.Diagnostics.Debug.WriteLine("C:" + C.Rows[0]["name"].ToString());
    //        if (C.Rows.Count == 0)
    //        {
    //            //swaprs(da, B, i + 1); 
    //            swaprs2(da, B, i + 1);
    //            da.SetSqlDescription(Sql.ShuffleLunch.ShuffleInfo.getC(A, B));
    //            C = da.Select(); if (C.Rows.Count > 0) System.Diagnostics.Debug.WriteLine("C2ok:" + C.Rows[0]["name"].ToString());
    //            if (C.Rows.Count == 0)
    //            {
    //                    da.SetSqlDescription(Sql.ShuffleLunch.ShuffleInfo.getC2(A, B));
    //                    C = da.Select();
    //            }

    //        }
    //        //1.1.4.チーム人数の多い順にで、A,B,Cさんと違うチーム かつ、前回AさんBさんCさんと違うグループの一人。D  
    //        da.SetSqlDescription(Sql.ShuffleLunch.ShuffleInfo.getD(A, B, C));
    //        //DataTable 
    //            D = da.Select();                 if (D.Rows.Count > 0) System.Diagnostics.Debug.WriteLine("D:" + D.Rows[0]["name"].ToString());
    //        if (D.Rows.Count == 0)
    //        {
    //            //swaprs(da, C, i + 1); 
    //            swaprs2(da, C, i + 1);
    //            da.SetSqlDescription(Sql.ShuffleLunch.ShuffleInfo.getD(A, B, C));
    //            D = da.Select(); if (D.Rows.Count > 0) System.Diagnostics.Debug.WriteLine("D2ok:" + D.Rows[0]["name"].ToString());
    //            if (D.Rows.Count == 0)
    //            {
    //                    da.SetSqlDescription(Sql.ShuffleLunch.ShuffleInfo.getD2(A, B, C));
    //                    D = da.Select();
    //            }
    //        }
    //        if (imod != 0 && t5cnt !=imod)
    //        {
    //            //1.1.4.チーム人数の多い順にで、A,B,C,Dさんと違うチーム かつ、前回AさんBさんCさんと違うグループの一人。D  
    //            da.SetSqlDescription(Sql.ShuffleLunch.ShuffleInfo.getE(A, B, C, D));
    //            //DataTable 
    //                E = da.Select();                  if (E.Rows.Count > 0) System.Diagnostics.Debug.WriteLine("E:" + E.Rows[0]["name"].ToString());
    //            if (E.Rows.Count == 0)
    //            {
    //                //swaprs(da, D, i + 1);
    //                swaprs2(da, D, i + 1);
    //                da.SetSqlDescription(Sql.ShuffleLunch.ShuffleInfo.getE(A, B, C,D));
    //                E = da.Select(); if (E.Rows.Count > 0) System.Diagnostics.Debug.WriteLine("E2ok:" + E.Rows[0]["name"].ToString());

    //                if (E.Rows.Count == 0)
    //                {
    //                     da.SetSqlDescription(Sql.ShuffleLunch.ShuffleInfo.getE2(A, B, C, D));
    //                     E = da.Select();
    //                }
    //            }
    //            //更新groupNo
    //            da.SetSqlDescription(Sql.ShuffleLunch.ShuffleInfo.setABCDE(i+1,A, B, C, D,E));
    //            da.ExecuteSQL();
    //            t5cnt++;
    //        }
    //        else
    //        {
    //            //更新groupNo
    //            da.SetSqlDescription(Sql.ShuffleLunch.ShuffleInfo.setABCD(i+1,A, B, C, D));
    //            da.ExecuteSQL();
    //        }

    //    }

    //    //最後のGroupNo = 0 を修正
    //    //updatelast(da);
    //    //leader set
    //    setleader2(da);

    //    //goupno leader 更新
    //    updateShuffleInfo(da);

    //    return true;

    //}
    //public static void swaprs(DataAccessOdbc da,DataTable dt,int i)
    //{
    //    String TeamName = "";
    //    if (A != null && A.Rows.Count != 0) TeamName += "'" + A.Rows[0]["TeamName"].ToString() + "',";
    //    if (B != null && B.Rows.Count != 0) TeamName += "'" + B.Rows[0]["TeamName"].ToString() + "',";
    //    if (C != null && C.Rows.Count != 0) TeamName += "'" + C.Rows[0]["TeamName"].ToString() + "',";
    //    if (D != null && D.Rows.Count != 0) TeamName += "'" + D.Rows[0]["TeamName"].ToString() + "',";
    //    if (E != null && E.Rows.Count != 0) TeamName += "'" + E.Rows[0]["TeamName"].ToString() + "',";
    //    TeamName = TeamName.TrimEnd(',');


    //    String GroupNoPre = "";
    //    if (A != null && A.Rows.Count != 0)  GroupNoPre = GroupNoPre + A.Rows[0]["GroupNoPre"].ToString() + ",";
    //    if (B != null && B.Rows.Count != 0)  GroupNoPre = GroupNoPre + B.Rows[0]["GroupNoPre"].ToString() + ",";
    //    if (C != null && C.Rows.Count != 0)  GroupNoPre = GroupNoPre + C.Rows[0]["GroupNoPre"].ToString() + ",";
    //    if (D != null && D.Rows.Count != 0)  GroupNoPre = GroupNoPre + D.Rows[0]["GroupNoPre"].ToString() + ",";
    //    if (E != null && E.Rows.Count != 0)  GroupNoPre = GroupNoPre + E.Rows[0]["GroupNoPre"].ToString() + ",";
    //    GroupNoPre = GroupNoPre.TrimEnd(',');

    //    da.SetSqlDescription(Sql.ShuffleLunch.ShuffleInfo.swaprspre(dt,i, TeamName, GroupNoPre));
    //    DataTable dt2 = da.Select();

    //    da.SetSqlDescription(Sql.ShuffleLunch.ShuffleInfo.swapupdate(dt,dt2,i));
    //    da.ExecuteSQL();

    //}
    ////swap対象レコードをDsへセット
    //public static void swapbasers(DataAccessOdbc da,String id)
    //{
    //    String s = "select top 1 * from dbo.tmpt t where t.GroupNo = 0 and t.TeamName <> '' and t.Name <> '' and id not in("+ id +")";
    //    da.SetSqlDescription(s);
    //    Ds = da.Select();
    //}
    //public static void swaprs2(DataAccessOdbc da, DataTable dt, int i)
    //{

    //    String TeamName = "";
    //    if (A != null && A.Rows.Count != 0) TeamName += "'" + A.Rows[0]["TeamName"].ToString() + "',";
    //    if (B != null && B.Rows.Count != 0) TeamName += "'" + B.Rows[0]["TeamName"].ToString() + "',";
    //    if (C != null && C.Rows.Count != 0) TeamName += "'" + C.Rows[0]["TeamName"].ToString() + "',";
    //    if (D != null && D.Rows.Count != 0) TeamName += "'" + D.Rows[0]["TeamName"].ToString() + "',";
    //    if (E != null && E.Rows.Count != 0) TeamName += "'" + E.Rows[0]["TeamName"].ToString() + "',";
    //    TeamName = TeamName.TrimEnd(',');
    //    //TeamName += "'" + Ds.Rows[0]["TeamName"].ToString() + "'";

    //    String GroupNoPre = "";
    //    if (A != null && A.Rows.Count != 0) GroupNoPre = GroupNoPre + A.Rows[0]["GroupNoPre"].ToString() + ",";
    //    if (B != null && B.Rows.Count != 0) GroupNoPre = GroupNoPre + B.Rows[0]["GroupNoPre"].ToString() + ",";
    //    if (C != null && C.Rows.Count != 0) GroupNoPre = GroupNoPre + C.Rows[0]["GroupNoPre"].ToString() + ",";
    //    if (D != null && D.Rows.Count != 0) GroupNoPre = GroupNoPre + D.Rows[0]["GroupNoPre"].ToString() + ",";
    //    if (E != null && E.Rows.Count != 0) GroupNoPre = GroupNoPre + E.Rows[0]["GroupNoPre"].ToString() + ",";
    //    GroupNoPre = GroupNoPre.TrimEnd(',');
    //    //GroupNoPre += Ds.Rows[0]["GroupNoPre"].ToString();

    //    String id = "";
    //    if (A != null && A.Rows.Count != 0) id = id + A.Rows[0]["id"].ToString() + ",";
    //    if (B != null && B.Rows.Count != 0) id = id + B.Rows[0]["id"].ToString() + ",";
    //    if (C != null && C.Rows.Count != 0) id = id + C.Rows[0]["id"].ToString() + ",";
    //    if (D != null && D.Rows.Count != 0) id = id + D.Rows[0]["id"].ToString() + ",";
    //    if (E != null && E.Rows.Count != 0) id = id + E.Rows[0]["id"].ToString() + ",";
    //    id = id.TrimEnd(',');
    //    //■ groupNo = 0の1レコードをDsへセット
    //    swapbasers(da,id);

    //    String s = "";
    //    //■■■■ swap 一覧 ■■■■■■■
    //    s += " select top 1 *                                                                                            " + Environment.NewLine;
    //    s += " from dbo.tmpt s                                                                                     " + Environment.NewLine;
    //    s += " where s.GroupNo not in                                                                              " + Environment.NewLine;
    //    s += "          (select distinct GroupNo from dbo.tmpt t where (    t.TeamName in(" + TeamName +")                " + Environment.NewLine;
    //    s += "                                           or t.GroupNoPre in(" + GroupNoPre + ")                           " + Environment.NewLine;
    //    s += "                                         )                                                           " + Environment.NewLine;
    //    s += "                                     and t.GroupNo <> 0                                              " + Environment.NewLine;
    //    s += "         )                                                                                           " + Environment.NewLine;
    //    s += "   and s.GroupNo <> 0                                                                                " + Environment.NewLine;
    //    s += " order by s.GroupNo                                                                                  " + Environment.NewLine;

    //    da.SetSqlDescription(s);
    //    DataTable dts = da.Select();
    //    if(dts.Rows.Count == 0)
    //    {
    //        string ss = "";

    //        ss += "   select top 1 *                                        " + Environment.NewLine;
    //        ss += "   from dbo.tmpt s                                       " + Environment.NewLine;
    //        ss += "   where s.GroupNo not in                                " + Environment.NewLine;
    //        ss += "            (select distinct GroupNo                     " + Environment.NewLine;
    //        ss += "               from dbo.tmpt t                           " + Environment.NewLine;
    //        ss += "              where t.GroupNoPre in(" + GroupNoPre + ")  " + Environment.NewLine;
    //        ss += "                and t.GroupNo <> 0                       " + Environment.NewLine;
    //        ss += "           )                                             " + Environment.NewLine;
    //        ss += "     and s.GroupNo <> 0                                  " + Environment.NewLine;
    //        ss += "   order by s.GroupNo                                    " + Environment.NewLine;

    //        da.SetSqlDescription(ss);
    //        dts = da.Select();

    //        if (dts.Rows.Count == 0)
    //        {
    //            string sss = "";

    //            sss += "   select top 1 *                                        " + Environment.NewLine;
    //            sss += "   from dbo.tmpt s                                       " + Environment.NewLine;
    //            sss += "   where /*s.GroupNo not in */                                " + Environment.NewLine;
    //            //sss += "            (select distinct GroupNo                     " + Environment.NewLine;
    //            //sss += "               from dbo.tmpt t                           " + Environment.NewLine;
    //            //sss += "              where t.GroupNoPre in(" + GroupNoPre + ")  " + Environment.NewLine;
    //            //sss += "                and t.GroupNo <> 0                       " + Environment.NewLine;
    //            //sss += "           )                                             " + Environment.NewLine;
    //            sss += "         s.GroupNo <> 0                                  " + Environment.NewLine;
    //            sss += "   order by /*s.GroupNo*/ newid()                                    " + Environment.NewLine;

    //            da.SetSqlDescription(sss);
    //            dts = da.Select();

    //        }

    //    }
    //    update2(da,dt, dts);

    //    //■■■■ end 

    //}
    ////dts in(ABCDE) 最大のDataTable
    ////dtslt select結果swap先
    //public static void update2(DataAccessOdbc da, DataTable dts,DataTable dtslt)
    //{
    //    String id0 = dtslt.Rows[0]["id"].ToString();
    //    //String TeamName0 = dt.Rows[0]["t2_TeamName"].ToString();
    //    //String GroupNoPre0 = dt.Rows[0]["t2_GroupNoPre"].ToString();
    //    String GroupNo0 = dtslt.Rows[0]["GroupNo"].ToString();

    //    String id = Ds.Rows[0]["id"].ToString();
    //    //String TeamName = dt.Rows[0]["t1_TeamName"].ToString();
    //    //String GroupNoPre = dt.Rows[0]["t1_GroupNoPre"].ToString();
    //    String GroupNo = Ds.Rows[0]["GroupNo"].ToString();

    //    String s = " update dbo.tmpt set GroupNo = " + GroupNo0 + " where id =" + id + " " + Environment.NewLine; // 0更新
    //    //s += " update dbo.tmpt set GroupNo = " + GroupNo + " where id =" + id0 + " " + Environment.NewLine; //他の作成済みグループ
    //    System.Diagnostics.Debug.WriteLine("swappre:" + "\n" + s);

    //    da.SetSqlDescription(s);
    //    da.ExecuteSQL();

    //    String ss = " update dbo.tmpt set GroupNo = " + GroupNo + " where id =" + id0 + " " + Environment.NewLine; ;
    //    System.Diagnostics.Debug.WriteLine("swappre:" + "\n" + ss);

    //    da.SetSqlDescription(ss);
    //    da.ExecuteSQL();


    //}

    //public static void setleader(DataAccessOdbc da)
    //{
    //    String s = "";
    //    s += "   update dbo.tmpt set LeaderFlg = 1       " + Environment.NewLine;
    //    s += "   where id in (                           " + Environment.NewLine;
    //    s += "   select max(s.id)                        " + Environment.NewLine;
    //    s += "     from dbo.tmpt s                       " + Environment.NewLine;
    //    s += "  group by s.GroupNo                       " + Environment.NewLine;
    //    s += "    )                                      " + Environment.NewLine;
    //    da.SetSqlDescription(s);
    //    da.ExecuteSQL();

    //}

    //public static void setleader2(DataAccessOdbc da)
    //{
    //    String s = "";

    //    //s += "      update dbo.tmpt set LeaderFlg = 1                                                                                                            " + Environment.NewLine;
    //    //s += "      where id in (select t.id                                                                                                                        " + Environment.NewLine;
    //    //s += "                     from dbo.tmpt t                                                                                                               " + Environment.NewLine;
    //    //s += "                     where t.rnd in ( select max(s.rnd)                                                                                            " + Environment.NewLine;
    //    //s += "                                        from dbo.tmpt s                                                                                            " + Environment.NewLine;
    //    //s += "                                       where exists ( select t.Name                                                                                " + Environment.NewLine;
    //    //s += "                                                        from dbo.ShuffleInfo t                                                                     " + Environment.NewLine;
    //    //s += "                                                       where t.ImportCnt = (select max(ss.ImportCnt)                                               " + Environment.NewLine;
    //    //s += "                                                                              from dbo.ShuffleInfo ss                                              " + Environment.NewLine;
    //    //s += "                                                                             where ss.Quarter =(  select case when q=1 then concat(y-1,'年度4Q')   " + Environment.NewLine;
    //    //s += "                                                                                                              else concat(y,'年度',q-1,'Q')        " + Environment.NewLine;
    //    //s += "                                                                                                                                                   " + Environment.NewLine;
    //    //s += "                                                                                                   from (  select top 1                            " + Environment.NewLine;
    //    //s += "                                                                                                                  SUBSTRING(t.Quarter,1,4) y       " + Environment.NewLine;
    //    //s += "                                                                                                                , SUBSTRING(t.Quarter,7,1) q       " + Environment.NewLine;
    //    //s += "                                                                                                             from dbo.ShuffleInfo t                " + Environment.NewLine;
    //    //s += "                                                                                                            where t.deleteDate IS NULL             " + Environment.NewLine;
    //    //s += "                                                                                                         order by t.Quarter desc                   " + Environment.NewLine;
    //    //s += "                                                                                                       ) t2                                        " + Environment.NewLine;
    //    //s += "                                                                                                    )                                              " + Environment.NewLine;
    //    //s += "                                                                                )                                                                  " + Environment.NewLine;
    //    //s += "                                                        and t.LeaderFlg =0                                                                         " + Environment.NewLine;
    //    //s += "                                                        and t.Name = s.Name                                                                        " + Environment.NewLine;
    //    //s += "                                                      )                                                                                            " + Environment.NewLine;
    //    //s += "                                     group by s.GroupNo                                                                                            " + Environment.NewLine;
    //    //s += "                                    )                                                                                                              " + Environment.NewLine;
    //    //s += "                 )                                                                                                                                 " + Environment.NewLine;

    //    s += "      update dbo.tmpt set LeaderFlg = 1                                                 " + Environment.NewLine;
    //    s += "      where id                                                                          " + Environment.NewLine;
    //    s += "         in (select t1.id                                                               " + Environment.NewLine;
    //    s += "               from dbo.tmpt t1                                                         " + Environment.NewLine;
    //    s += "              where t1.rnd                                                              " + Environment.NewLine;
    //    s += "                in ( select max(s.rnd)                                                  " + Environment.NewLine;
    //    s += "                       from dbo.tmpt s                                                  " + Environment.NewLine;
    //    s += "                      where exists                                                      " + Environment.NewLine;
    //    s += "                         ( select t.Name                                                " + Environment.NewLine;
    //    s += "                             from dbo.ShuffleInfo t                                     " + Environment.NewLine;
    //    s += "                            where t.ImportCnt =                                         " + Environment.NewLine;
    //    s += "                                 ( select max(ss.ImportCnt)                             " + Environment.NewLine;
    //    s += "                                     from dbo.ShuffleInfo ss                            " + Environment.NewLine;
    //    s += "                                    where ss.Quarter =                                  " + Environment.NewLine;
    //    s += "                                     (  select case when q=1                            " + Environment.NewLine;
    //    s += "                                                    then concat(y-1,'年度4Q')           " + Environment.NewLine;
    //    s += "                                                    else concat(y,'年度',q-1,'Q')       " + Environment.NewLine;
    //    s += "                                                   end                                  " + Environment.NewLine;
    //    s += "                                         from (  select top 1                           " + Environment.NewLine;
    //    s += "                                                           SUBSTRING(u.Quarter,1,4) y   " + Environment.NewLine;
    //    s += "                                                         , SUBSTRING(u.Quarter,7,1) q   " + Environment.NewLine;
    //    s += "                                                    from dbo.ShuffleInfo u              " + Environment.NewLine;
    //    s += "                                                    where u.deleteDate IS NULL          " + Environment.NewLine;
    //    s += "                                                order by u.Quarter desc                 " + Environment.NewLine;
    //    s += "                                             ) t2                                       " + Environment.NewLine;
    //    s += "                                         )                                              " + Environment.NewLine;
    //    s += "                                  )                                                     " + Environment.NewLine;
    //    s += "                             and t.LeaderFlg =0                                         " + Environment.NewLine;
    //    s += "                             and t.Name = s.Name                                        " + Environment.NewLine;
    //    s += "                             )                                                          " + Environment.NewLine;
    //    s += "                 group by s.GroupNo                                                     " + Environment.NewLine;
    //    s += "                 )                                                                      " + Environment.NewLine;
    //    s += "            )                                                                           " + Environment.NewLine;

    //    da.SetSqlDescription(s);
    //    da.ExecuteSQL();

    //    string ss="";

    //    ss += "      update dbo.tmpt set LeaderFlg = 1                                                     " + Environment.NewLine;
    //    ss += "      where id in ( select tt.id                                                            " + Environment.NewLine;
    //    ss += "                      from dbo.tmpt tt                                                      " + Environment.NewLine;
    //    ss += "                     where tt.rnd in ( select max(s.rnd)                                    " + Environment.NewLine;
    //    ss += "                                         from dbo.tmpt s                                    " + Environment.NewLine;
    //    ss += "                                        where not exists( /* リーダフラグがひとつもない */  " + Environment.NewLine;
    //    ss += "                                                          select t.GroupNo                  " + Environment.NewLine;
    //    ss += "                                                            from dbo.tmpt t                 " + Environment.NewLine;
    //    ss += "                                                           where t.LeaderFlg = 1            " + Environment.NewLine;
    //    ss += "                                                             and t.GroupNo = s.GroupNo      " + Environment.NewLine;
    //    ss += "                                                         group by t.GroupNo                 " + Environment.NewLine;
    //    ss += "                                                        )                                   " + Environment.NewLine;
    //    ss += "                                       group by s.GroupNo                                   " + Environment.NewLine;
    //    ss += "                                      )                                                     " + Environment.NewLine;
    //    ss += "                  )                                                                         " + Environment.NewLine;

    //    da.SetSqlDescription(ss);
    //    da.ExecuteSQL();


    //}

    //public static void updateShuffleInfo(DataAccessOdbc da)
    //{
    //    String s = "";
    //    s += "   update dbo.ShuffleInfo                 " + Environment.NewLine;
    //    s += "      set LeaderFlg = tt.LeaderFlg        " + Environment.NewLine;
    //    s += "        , GroupNo   = tt.GroupNo          " + Environment.NewLine;
    //    s += "    from (                                " + Environment.NewLine;
    //    s += "             select *                     " + Environment.NewLine;
    //    s += "          from dbo.tmpt s                 " + Environment.NewLine;
    //    s += "    )   tt                                " + Environment.NewLine;
    //    s += "    where tt.sid = dbo.ShuffleInfo.Id     " + Environment.NewLine;

    //    da.SetSqlDescription(s);
    //    da.ExecuteSQL();

    //}
    //public static String updatelast(DataAccessOdbc da)
    //{
    //    String teamname = Ds.Rows[0]["TeamName"].ToString();
    //    String GroupNoPre = Ds.Rows[0]["GroupNoPre"].ToString();

    //    String s = "";
    //    s += "  select top 1 s.GroupNo                                                                             " + Environment.NewLine;
    //    s += "   from dbo.tmpt s                                                                                   " + Environment.NewLine;
    //    s += "   where s.GroupNo not in                                                                            " + Environment.NewLine;
    //    s += "            (select distinct GroupNo                                                                 " + Environment.NewLine;
    //    s += "               from dbo.tmpt t                                                                       " + Environment.NewLine;
    //    s += "              where (    t.TeamName in('" + teamname + "')                                           " + Environment.NewLine;
    //    s += "                      or t.GroupNoPre in("+ GroupNoPre +")                                           " + Environment.NewLine;
    //    s += "                    )                                                                                " + Environment.NewLine;
    //    s += "                and t.GroupNo <> 0                                                                   " + Environment.NewLine;
    //    s += "           )                                                                                         " + Environment.NewLine;
    //    s += "     and s.GroupNo <> 0                                                                              " + Environment.NewLine;
    //    s += "     and s.GroupNo in (                                                                              " + Environment.NewLine;
    //    s += "                        select GroupNo                                                               " + Environment.NewLine;
    //    s += "                       from dbo.tmpt t                                                               " + Environment.NewLine;
    //    s += "                       where t.GroupNo <> 0                                                          " + Environment.NewLine;
    //    s += "                      group by GroupNo                                                               " + Environment.NewLine;
    //    s += "                             having count(*) < 5                                                     " + Environment.NewLine;
    //    s += "                       )                                                                             " + Environment.NewLine;
    //    s += "   order by s.GroupNo                                                                                " + Environment.NewLine;

    //    da.SetSqlDescription(s);
    //    DataTable dt = da.Select();

    //    String rtn = dt.Rows[0]["GroupNo"].ToString();

    //    return rtn;

    //}



    //public static Boolean MakeShuffle(DataAccessOdbc da)
    //{
    //    // 開始ID
    //    int StartId = 0;
    //    // 社員数
    //    int MaxMemberNum = 0;
    //    // 総グループ数
    //    int MaxGroupNum;
    //    // 余り人数
    //    int RemNo;
    //    // チーム名ハッシュテーブル
    //    Hashtable ht = new Hashtable();

    //    da.SetSqlDescription(Sql.ShuffleLunch.ShuffleInfo.SelectNewQuarterInfo());
    //    DataTable dt = da.Select();

    //    MaxMemberNum = dt.Rows.Count;

    //    // 1件も取得できなかった場合falseを返す
    //    if (MaxMemberNum == 0)
    //        return false;

    //    // 今期シャッフル済みの場合は未処理で返却
    //    String chkGroup = dt.Rows[0][2].ToString();
    //    if (chkGroup != null && chkGroup != "")
    //        return false;

    //    // ハッシュテーブルにID-チーム名を紐付けて格納
    //    for (int i = 0; i < MaxMemberNum; i++)
    //    {
    //        ht.Add(dt.Rows[i][0].ToString(), dt.Rows[i][1].ToString());
    //        if (StartId == 0)
    //            // 開始のIDを保持(ランダム用)
    //            StartId = int.Parse(dt.Rows[i][0].ToString());
    //    }

    //    MaxGroupNum = MaxMemberNum / CNT_IN_GROUP;
    //    RemNo = MaxMemberNum % CNT_IN_GROUP;

    //    // グループリスト作成
    //    int[][] GroupList = CreateGroupList(MaxGroupNum, RemNo);

    //    UniqueRandom unq_rand = new UniqueRandom(StartId, StartId + MaxMemberNum - 1);

    //    for (int tmpGroupIdx = 0; tmpGroupIdx < MaxMemberNum; tmpGroupIdx++)
    //    {
    //        // 格納するグループ番号
    //        int tmpGroupNum = tmpGroupIdx % MaxGroupNum;

    //        int Id = unq_rand.urand();
    //        //int Id = tmpGroupIdx + 1;

    //        // グループ内重複チェック（チェック後DB登録）
    //        GroupList = CheckGroup(
    //            tmpGroupNum, GroupList, Id, MaxGroupNum, MaxMemberNum, ht, da);

    //    }

    //    return true;
    //}

    //#endregion

    //#region グループ内重複チェック処理

    //// グループ内重複チェック
    //public static int[][] CheckGroup(
    //    int StartGroupNum, int[][] GroupList, int Id, int MaxGroupNum, 
    //    int MaxMemberNum, Hashtable ht, DataAccessOdbc da)
    //{
    //    // 作業グループ番号
    //    int WorkGroupNum = StartGroupNum;
    //    int OrigGroupNum = StartGroupNum;

    //    // 重複カウント
    //    int duplicateCnt = 0;

    //    // 空きのあるグループ一覧
    //    int[] vacancyGroupList = new int[MaxGroupNum];

    //    // 現在のチーム
    //    String nowTeamName = (String)ht[Id.ToString()];

    //    // グループ数分ループ
    //    for (int tmpGrpCnt = 0; tmpGrpCnt < MaxGroupNum; tmpGrpCnt++)
    //    {
    //        WorkGroupNum = OrigGroupNum + tmpGrpCnt;
    //        if (WorkGroupNum >= MaxGroupNum)
    //            // グループの最大値を超えた場合0から
    //            WorkGroupNum = WorkGroupNum - MaxGroupNum;

    //        Boolean insertFlg = true;
    //        Boolean dupCntUpFlg = true;

    //        // 1グループ内のメンバーループ
    //        for (int i = 0; i < GroupList[WorkGroupNum].Length; i++)
    //        {
    //            String compTeamName = (String)ht[GroupList[WorkGroupNum][i].ToString()];

    //            if (nowTeamName == compTeamName)
    //            {
    //                // 1グループにつき1回のみ重複カウント
    //                if (dupCntUpFlg)
    //                {
    //                    duplicateCnt++;
    //                    dupCntUpFlg = false;

    //                    // 重複しているグループが最大グループ数を超えていない場合
    //                    // このグループではInsertしない
    //                    if (duplicateCnt < MaxGroupNum)
    //                    {
    //                        insertFlg = false;
    //                    }
    //                }
    //            }

    //            if (GroupList[WorkGroupNum][i] == 0)
    //            {
    //                // 空きグループリストとして登録
    //                vacancyGroupList[WorkGroupNum] = 1;

    //                if (insertFlg)
    //                {
    //                    GroupList[WorkGroupNum][i] = Id;
    //                    UpdateDB(WorkGroupNum, i, Id, ht, da);

    //                    return GroupList;
    //                }
    //            }
    //        }
    //    }

    //    // すべて終了してどこにも当てはまらなかった場合
    //    // (重複で使用できる枠が存在しなかった時など)
    //    for (int i = 0; i < vacancyGroupList.Length; i++)
    //    {
    //        // 空きのあるグループを検索
    //        if (vacancyGroupList[i] == 1)
    //        {
    //            // 空いているインデックスを検索
    //            for (int j = 0; j < GroupList[i].Length; j++)
    //            {
    //                if (GroupList[i][j] == 0)
    //                {
    //                    // IDで埋める
    //                    GroupList[i][j] = Id;
    //                    UpdateDB(i, j, Id, ht, da);

    //                    return GroupList;
    //                }
    //            }
    //        }
    //    }

    //    return GroupList;
    //}

    //#endregion


    //#region DB登録処理

    //// DB登録処理
    //public static Boolean UpdateDB
    //    (int WorkGroupNum, int WorkMemberNum, int Id, Hashtable ht, DataAccessOdbc da)
    //{
    //    Boolean LeaderFlg = false;
    //    if (WorkMemberNum == 0)
    //        LeaderFlg = true;

    //    da.SetSqlDescription(Sql.ShuffleLunch.ShuffleInfo.Update(Id,WorkGroupNum + 1,LeaderFlg));
    //    da.ExecuteSQL();

    //    return true;
    //}

    //#endregion

    //#region グループリスト作成

    //// グループリストを作成する
    //// 前半部はグループの数、後半部はグループ内人数分作成
    //// (余りが入るグループはCNT_IN_GROUP+1)
    //public static int[][] CreateGroupList(int MaxGroupNum, int RemNo)
    //{
    //    int[][] tmpCnt = new int[MaxGroupNum][];

    //    for (int i = 0; i < MaxGroupNum; i++)
    //    {
    //        if (RemNo > 0)
    //        {
    //            tmpCnt[i] = new int[CNT_IN_GROUP + 1];
    //            RemNo -= 1;
    //        }
    //        else
    //        {
    //            tmpCnt[i] = new int[CNT_IN_GROUP];
    //        }
    //    }

    //    return tmpCnt;
    //}

    #endregion

}
