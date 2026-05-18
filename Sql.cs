using System;
using System.Collections.Generic;
using System.Web;

/// <summary>
/// Sql の概要の説明です
/// </summary>
public class Sql
{
    public Sql()
    {
    }

    #region 社内データベース（メール抽出）

    public class RequestMaker
    {
        /// <summary>
        /// NRI抽出ツールのアドレス帳リスト
        /// </summary>
        public class DiscountMailRegist
        {
            /// <summary>
            /// NRI抽出ツールのアドレス帳リスト
            /// </summary>
            /// <param name="listName"></param>
            /// <returns></returns>
            public static String Select(String listName)
            {
                String strSql;
                strSql = " SELECT" +
                            "     DISCOUNT_ID AS DiscountId," +
                            "     CASE" +
                            "         WHEN ML_KIND IN ('11', '13', '17' , '23', '24') THEN 'eSHOP'" +
                            "         WHEN ML_KIND IN ('51', '52', '54') THEN 'メーカー'" +
                            "         ELSE 'その他'" +
                            "     END AS MailKind," +
                            "     DISCOUNT_TITLE AS DiscountTitle," +
                            "     FINISH_DATE AS FinishDate," +
                            "     EMAIL_COUNT As EmailCount" +
                            " FROM SRCNXT20.DISCOUNT_MAIL_REGIST" +
                            " WHERE EXPECT_FINISH_DATE > sysdate - 30";

                if (listName != null && listName != "")
                {
                    strSql = strSql + "AND DISCOUNT_TITLE LIKE '%"
                        + listName + "%'";
                }

                strSql = strSql + " ORDER BY DiscountId DESC ";

                strSql = strSql.Replace("'", "''");

                strSql = "SELECT * FROM OPENQUERY(SNV, '" + strSql + "')";

                return strSql;
            }
        }

        /// <summary>
        /// プロダクトマスタークラス
        /// </summary>
        public class EcProductMaster
        {
            /// <summary>
            /// プロダクトマスターからリストを取得（
            /// </summary>
            /// <param name="serialHeadList"></param>
            /// <param name="productCodeList"></param>
            /// <param name="productName"></param>
            /// <returns></returns>
            public static String Select(String[] serialHeadList, String[] productCodeList, String productName)
            {
                String strSql = "SELECT ";
                // 検索条件に指定がない場合はTOP50を取得
                if ((serialHeadList.Length == 0 || serialHeadList[0] == "") &&
                    (productCodeList.Length == 0 || productCodeList[0] == "") &&
                    productName == "")
                {
                    strSql = strSql + " TOP 50 ";
                }
                strSql = strSql +
                    "   SERIAL_HEAD as SerialHead, PRODUCT_CODE as ProductCode, PRODUCT_NAME as ProductName " +
                    " FROM [eSHOP].[dbo].[EC_PRODUCT_MASTER]" +
                    " WHERE ";
                // 検索条件によってSQLを変更
                if (serialHeadList.Length > 0 && serialHeadList[0] != "")
                {
                    strSql = strSql + "SERIAL_HEAD IN (";
                    foreach (String serialHead in serialHeadList)
                        strSql = strSql + "'" + serialHead.Trim() + "',";
                    strSql = strSql.Substring(0, strSql.Length - 1);
                    strSql = strSql + ") AND ";
                }
                if (productCodeList.Length > 0 && productCodeList[0] != "")
                {
                    strSql = strSql + "PRODUCT_CODE IN (";
                    foreach (String productCode in productCodeList)
                        strSql = strSql + "'" + productCode.Trim() + "',";
                    strSql = strSql.Substring(0, strSql.Length - 1);
                    strSql = strSql + ") AND ";
                }
                if (productName != "")
                {
                    strSql = strSql + "PRODUCT_NAME LIKE '%" + productName.Trim() + "%' AND ";
                }

                strSql = strSql +
                    "   PRODUCT_NAME NOT LIKE '%【%' " +
                    " ORDER BY REGIST_DATE DESC";

                return strSql;
            }

            /// <summary>
            /// プロダクトマスターからリストを取得
            /// </summary>
            /// <param name="serialHead"></param>
            /// <param name="productCode"></param>
            /// <param name="productName"></param>
            /// <returns></returns>
            public static String Select(String serialHead, String productCode, String productName)
            {
                String[] serialHeadList = { serialHead };
                String[] productCodeList = { productCode };

                return Select(serialHeadList, productCodeList, productName);
            }
        }

        /// <summary>
        /// パラメータクラス
        /// </summary>
        public class Parameter
        {
            /// <summary>管理番号</summary>
            public String RequestNo;

            /// <summary>管理番号 枝番</summary>
            public String RequestSubNo;

            /// <summary>管理番号 枝番</summary>
            public String RequestFrom;

            /// <summary>依頼日</summary>
            public String RequestDate;

            /// <summary>抽出予定日（希望日）</summary>
            public String ExecuteDate;

            /// <summary>差し込みタグ</summary>
            public String ColumnsName;

            /// <summary>差し込みフォーマット</summary>
            public String SqlFormat;

            /// <summary>リスト名</summary>
            public String ListName;

            /// <summary>Forcastのメール種別（メーカー/eSHOP/サポート）</summary>
            public String MailKind;

            /// <summary>対象者の条件詳細</summary>  
            public String TargetDescription;

            /// <summary>除外対象の条件詳細</summary>  
            public String RemoveDescription;

            /// <summary>備考</summary>  
            public String Note;

            /// <summary>対象者を格納するテーブル名</summary>  
            public String TableName;

            /// <summary>対象条件リストID（指定なしの場合は-1）</summary>  
            public String SerialPackageNo;

            /// <summary>除外条件リストID（指定なしの場合は-1）</summary>  
            public String SerialPackageNoDel;

            /// <summary>対象RMSライセンスID、複数ある場合は","区切り</summary>  
            public String RmsLicenceId;

            /// <summary>除外RMSライセンスID、複数ある場合は","区切り</summary>  
            public String RmsLicenceIdDel;

            /// <summary>プッシュ元管理番号</summary>  
            public String Push;

            /// <summary>除外リスト管理番号</summary>  
            public String PushDel;

            /// <summary>プッシュ元管理番号（NRI様ツール）</summary>  
            public String PushTool;

            /// <summary>除外リスト管理番号（NRI様ツール）</summary>  
            public String PushToolDel;

            /// <summary>かも除外対象日（開始キャンペーン）</summary>  
            public String KamoDelDate;

            /// <summary>かも除外対象日（終了キャンペーン）</summary>  
            public String KamoPushDelDate;

            /// <summary>特殊テーブル</summary>  
            public String BatchTableName;

            /// <summary>除外特殊テーブル</summary>  
            public String BatchTableNameDel;
        }

        /// <summary>
        /// プルダウンマスタクラス
        /// </summary>
        public class PulldownMaster
        {
            /// <summary>
            /// プルダウンリストを取得する
            /// </summary>
            /// <param name="pulldownName">プルダウン名</param>
            /// <returns></returns>
            public static String SelectText(String pulldownName)
            {
                String strSql = "";
                strSql = strSql +
                    " SELECT Text, SelectValue " +
                    " FROM PulldownMaster " +
                    " WHERE PulldownName = '" +
                    pulldownName + "'";

                return strSql;
            }

            /// <summary>
            /// テキストから値を取得する
            /// </summary>
            /// <param name="pulldownName">プルダウン名</param>
            /// <param name="text">テキスト</param>
            /// <returns></returns>
            public static String SelectValue(String pulldownName, String text)
            {
                String strSql = "";
                strSql = strSql +
                    " SELECT SelectValue" +
                    " FROM PulldownMaster " +
                    " WHERE PulldownName = '" +
                    pulldownName + "'" +
                    " AND Text = '" +
                    text.Trim() + "'";

                return strSql;
            }
        }

        /// <summary>
        /// 承認ステータスマスタクラス
        /// </summary>
        public class ApprovalStatusMaster
        {
            /// <summary>
            /// プルダウンリストを取得する
            /// </summary>
            /// <param name="approvalStatusName">プルダウン名</param>
            /// <returns></returns>
            public static String SelectText()
            {
                String strSql = "";
                strSql = strSql +
                    " SELECT ApprovalStatusId, ApprovalStatusName " +
                    " FROM ApprovalStatusMaster ";

                return strSql;
            }

            /// <summary>
            /// テキストから値を取得する
            /// </summary>
            /// <param name="approvalStatusName">テキスト</param>
            /// <returns></returns>
            public static String SelectValue(String approvalStatusName)
            {
                String strSql = "";
                strSql = strSql +
                    " SELECT ApprovalStatusId" +
                    " FROM ApprovalStatusMaster " +
                    " WHERE ApprovalStatusName = '" +
                    approvalStatusName + "'";

                return strSql;
            }

            /// <summary>
            /// 値からテキストを取得する
            /// </summary>
            /// <param name="approvalStatusId">ID</param>
            /// <returns></returns>
            public static String SelectName(int approvalStatusId)
            {
                String strSql = "";
                strSql = strSql +
                    " SELECT ApprovalStatusName" +
                    " FROM ApprovalStatusMaster " +
                    " WHERE ApprovalStatusId = " +
                    approvalStatusId;

                return strSql;
            }
        }

        /// <summary>
        /// プルダウンマスタクラス
        /// </summary>
        public class ApprovalStatusTransferMaster
        {
            /// <summary>
            /// プルダウンリストを取得する
            /// </summary>
            /// <param name="currentStatusId">現在の状態ID</param>
            /// <param name="functionCode">機能コード</param>
            /// <returns></returns>
            public static String SelectStatus(String currentStatusId, String functionCode)
            {
                String strSql = "";
                strSql = strSql +
                    " SELECT NextStatusId, NoticeMailTo, NoticeMailCc," +
                    "        NoticeSendMailFlag " +
                    " FROM ApprovalStatusTransferMaster " +
                    " WHERE CurrentStatusId = '" + currentStatusId + "'" +
                    " AND FunctionCode = '" + functionCode + "'";

                return strSql;
            }
        }

        /// <summary>
        /// コメントテーブルクラス
        /// </summary>
        public class Comments
        {
            /// <summary>
            /// IDに紐付くコメントを取得
            /// </summary>
            /// <param name="Id">メールID</param>
            /// <returns></returns>
            public static String Select(String Id)
            {
                String strSql = "";
                strSql = strSql +
                    " SELECT " +
                    "   Comment, " +
                    "   CommentUser, " +
                    "   CommentTime, " +
                    "   SysLogFlag " +
                    " FROM Comments" +
                    " WHERE DeleteDate IS NULL" +
                    " AND Id = " + Id +
                    " ORDER BY CommentTime DESC";

                return strSql;
            }

            /// <summary>
            /// コメントを新規作成
            /// </summary>
            /// <param name="Id">メールID</param>
            /// <param name="Comment">コメント</param>
            /// <param name="CommentUser">コメントユーザー</param>
            /// <returns></returns>
            public static String Insert(String Id, String Comment, String CommentUser)
            {
                Comment = Comment.Replace("'", "''");

                String strSql = "";
                strSql =
                    " INSERT INTO Comments VALUES(" +
                    Id + "," +                  // メールID
                    "'" + Comment + "'," +      // コメント
                    "'" + CommentUser + "'," +  // コメントユーザー名
                    "     GETDATE()," +         // コメント時刻
                    "     0," +                 // システムログフラグ
                    "     null" +               // 削除日付
                    " )";

                return strSql;
            }

            /// <summary>
            /// コメントを新規作成
            /// </summary>
            /// <param name="Id">メールID</param>
            /// <param name="Comment">コメント</param>
            /// <param name="CommentUser">コメントユーザー</param>
            /// <returns></returns>
            public static String InsertSYS(String Id, String Comment, String CommentUser)
            {
                String strSql = "";
                strSql =
                    " INSERT INTO Comments VALUES(" +
                    Id + "," +                  // メールID
                    "'" + Comment + "'," +      // コメント
                    "'" + CommentUser + "'," +  // コメントユーザー名
                    "     GETDATE()," +         // コメント時刻
                    "     1," +                 // システムログフラグ
                    "     null" +               // 削除日付
                    " )";

                return strSql;
            }
        }

        /// <summary>
        /// メール配信予定リストテーブルクラス
        /// </summary>
        public class MailScheduleList
        {
            /// <summary>
            /// メール配信予定リスト 最新100件を取得
            /// </summary>
            /// <param name="kindIdList">種別</param>
            /// <param name="listName">リスト名</param>
            /// <param name="approvalStatusIdList">進捗状況</param>
            /// <param name="fromDate">開始期間</param>
            /// <param name="toDate">終了期間</param>
            /// <param name="timeSort">時間でソート</param>
            /// <returns></returns>
            public static String Select(List<String> kindIdList, String listName, 
                List<String> approvalStatusIdList, String fromDate, String toDate, Boolean timeSort)
            {
                listName = listName.Replace("'", "''");

                String strSql = "";
                strSql = strSql +
                    " SELECT TOP 1000 " +
                    "   CONVERT(VARCHAR,m.SendScheduleDate,111) as SendScheduleDate, " +
                    "   m.TagCount as TagCount, " +
                    "   mkm.KindName as KindName," +
                    "   m.ListName as ListName," +
                    "   m.AddressName as AddressName," +
                    "   m.EmailCount as EmailCount, " +
                    "   CONVERT(VARCHAR,m.SendDate,111) as SendDate, " +
                    "   CONVERT(VARCHAR(5),m.SendDate,108) as SettingTime, " +
                    "   asm.ApprovalStatusName as ApprovalStatusName, " +
                    "   m.Id as Id, " +
                    "   m.SendDefaultTime as SendDefaultTime" +
                    " FROM MailScheduleList as m" +
                    " INNER JOIN MailKindMaster AS mkm" +
                    "     ON m.KindId = mkm.KindId" +
                    " INNER JOIN ApprovalStatusMaster AS asm" +
                    "     ON m.ApprovalStatusId = asm.ApprovalStatusId" +
                    " WHERE m.DeleteDate IS NULL";

                //メール依頼元が指定されている
                if (kindIdList.Count > 0)
                {
                    strSql = strSql +
                    " AND m.KindId in (";

                    foreach( String kindId in kindIdList )
                    {
                        strSql = strSql + kindId + ",";
                    }

                    strSql = strSql.TrimEnd(',') + ") ";
                }
                //リスト名称が指定されている
                if (listName.Length > 0)
                {
                    strSql = strSql +
                    " AND m.ListName LIKE '%" + listName + "%'";
                }
                //進捗状況が指定されている
                if (approvalStatusIdList.Count > 0)
                {
                    strSql = strSql +
                    " AND m.ApprovalStatusId in (";

                    foreach (String approvalStatusId in approvalStatusIdList)
                    {
                        strSql = strSql + approvalStatusId + ",";
                    }

                    strSql = strSql.TrimEnd(',') + ") ";
                }
                //From日付が設定されている
                if (fromDate != "")
                {
                    strSql = strSql +
                    " AND m.SendScheduleDate >= '" + fromDate + "'";
                }
                //To日付が設定されている
                if (toDate != "")
                {
                    strSql = strSql +
                    " AND m.SendScheduleDate <= '" + toDate + "' ";
                }
                //時刻でソート
                if (timeSort)
                {
                    strSql = strSql +
                        " ORDER BY m.SendScheduleDate, SendDate, SettingTime";
                }
                else
                {
                    strSql = strSql +
                        " ORDER BY m.SendScheduleDate, mkm.Sort, m.Id";
                }

                return strSql;
            }

            /// <summary>
            /// 一意のIDを取得
            /// </summary>
            /// <returns></returns>
            public static String SelectNewId()
            {
                String strSql = "";
                strSql = strSql +
                    " SELECT " +
                    "   MAX(Id)+1" +
                    " FROM MailScheduleList";

                return strSql;
            }

            /// <summary>
            /// 状態IDを取得
            /// </summary>
            /// <param name="Id">種別</param>
            /// <returns></returns>
            public static String SelectApprovalStatusId(String Id)
            {
                String strSql = "";
                strSql = strSql +
                    " SELECT " +
                    "   ApprovalStatusId " +
                    " FROM MailScheduleList" +
                    " WHERE Id = " + Id;

                return strSql;
            }

            /// <summary>
            /// 状態IDを取得
            /// </summary>
            /// <param name="Id">種別</param>
            /// <returns></returns>
            public static String SelectTestMailDir(String Id)
            {
                String strSql = "";
                strSql = strSql +
                    " SELECT " +
                    "   TestMailDirectory " +
                    " FROM MailScheduleList" +
                    " WHERE Id = " + Id;

                return strSql;
            }


            /// <summary>
            /// IDを指定して詳細情報を取得
            /// </summary>
            /// <param name="Id">種別</param>
            /// <returns></returns>
            public static String SelectId(String Id)
            {
                String strSql = "";
                strSql = strSql +
                    " SELECT " +
                    "   CONVERT ( VARCHAR, m.SendScheduleDate, 111 ) as SendScheduleDate, " +
                    "   m.TagCount as TagCount, " +
                    "   mkm.KindName as KindName," +
                    "   m.ListName as ListName," +
                    "   m.AddressName as AddressName," +
                    "   m.EmailCount as EmailCount, " +
                    "   CONVERT ( VARCHAR, m.SendDate, 111 ) as SendDate, " +
                    "   CONVERT ( VARCHAR, m.SendDate, 108 ) as SettingTime, " +
                    "   asm.ApprovalStatusName as ApprovalStatusName, " +
                    "   m.Id as Id," +
                    "   m.SubjectNote as SubjectNote, " +
                    "   m.adbook as AdBook " +
                    " FROM MailScheduleList as m" +
                    " INNER JOIN MailKindMaster AS mkm" +
                    "     ON m.KindId = mkm.KindId " +
                    " INNER JOIN ApprovalStatusMaster AS asm " +
                    "     ON m.ApprovalStatusId = asm.ApprovalStatusId " +
                    " WHERE m.Id = " + Id;

                return strSql;
            }

            /// <summary>
            /// 新規作成
            /// </summary>
            /// <param name="SendScheduleDate">配信予定日</param>
            /// <param name="KindId">種別ID</param>
            /// <param name="ListName">原稿名</param>
            /// <param name="TagCount">差し込みタグ数</param>
            /// <param name="ApprovalStatusId">状態ID</param>
            /// <returns></returns>
            public static String Insert(String Id, String SendScheduleDate, String KindId,
                String ListName, String TagCount)
            {
                ListName = ListName.Replace("'", "''");

                String strSql = "";
                strSql =
                    " INSERT INTO MailScheduleList VALUES(" +
                    "      " + Id + "," +                               // メールID
                    "      '" + SendScheduleDate + "'," +               // 配信予定日
                    "      " + KindId + "," +                           // 種別ID
                    "      '" + ListName + "'," +                       // 原稿名
                    "      " + TagCount + "," +                         // 差し込みタグ数
                    "      1," +                                        // 状態ID(1:未作業 固定)
                    "      null," +                                     // Forcastアドレス帳名称
                    "      null," +                                     // 原稿の備考名
                    "      null," +                                     // 配信日
                    "      0," +                                        // 在庫不足フラグ
                    "      0," +                                        // Webページ参照フラグ
                    "      null," +                                     // メール配信数
                    "      null," +                                     // アドレス帳コード
                    "      '/" + DateTime.Now.ToString("yyyyMMdd") +
                            "/" + Id + "/'," +                          // テストメールフォルダパス
                    "      null," +                                     // 配信目安時間
                    "      null," +                                     // 削除日時
                    "      'web'," +                                    // 作成ユーザー名
                    "      GETDATE()," +                                // 作成時間
                    "      'web'," +                                    // 最終更新ユーザー名
                    "      GETDATE()" +                                 // 最終更新時間
                    " )";

                return strSql;
            }

            /// <summary>
            /// IDを指定して基本情報を更新
            /// </summary>
            /// <param name="Id">ID</param>
            /// <param name="SendScheduleDate">配信予定日</param>
            /// <param name="KindId">種別</param>
            /// <param name="TagCount">差し込み数</param>
            /// <param name="ListName">原稿名</param>
            /// <returns></returns>
            public static String UpdateInfo(String Id, String SendScheduleDate, String KindId,
                String TagCount, String ListName)
            {
                ListName = ListName.Replace("'", "''");

                String strSql = "";
                strSql =
                    " UPDATE MailScheduleList SET" +
                    "   SendScheduleDate = '" + SendScheduleDate + "'," +   // 配信予定日
                    "   KindId = '" + KindId + "'," +                       // 種別
                    "   TagCount = " + TagCount + "," +                     // 差し込み数
                    "   ListName = '" + ListName + "'," +                   // リスト名
                    "   UpdateUser = 'web'," +                              // 更新者
                    "   UpdateDate = GETDATE()" +                           // 更新日時
                    " WHERE Id = " + Id;

                return strSql;
            }

            /// <summary>
            /// IDを指定してアドレス名を更新
            /// </summary>
            /// <param name="Id">ID</param>
            /// <param name="addressName">アドレス名</param>
            /// <param name="adBook">アドレス帳コード</param>
            /// <param name="approvalStatusId">状態ID</param>
            /// <returns></returns>
            public static String UpdateAddrName(String Id, String addressName, String adBook, String approvalStatusId)
            {
                addressName = addressName.Replace("'", "''");

                String strSql = "";
                strSql =
                    " UPDATE MailScheduleList SET" +
                    "   AddressName = '" + addressName + "'," +             // アドレス名
                    "   ApprovalStatusId = " + approvalStatusId + "," +     // 状態ID
                    "   adbook = '" + adBook + "'," +                       // アドレス帳コード
                    "   UpdateUser = 'web'," +                              // 更新者
                    "   UpdateDate = GETDATE()" +                           // 更新日時
                    " WHERE Id = " + Id;

                return strSql;
            }

            /// <summary>
            /// IDを指定して原稿備考名を更新
            /// </summary>
            /// <param name="Id">ID</param>
            /// <param name="subjectNote">原稿備考名</param>
            /// <param name="approvalStatusId">状態ID</param>
            /// <returns></returns>
            public static String UpdateSubjectNote(String Id, String subjectNote, String approvalStatusId)
            {
                subjectNote = subjectNote.Replace("'", "''");

                String strSql = "";
                strSql =
                    " UPDATE MailScheduleList SET" +
                    "   SubjectNote = '" + subjectNote + "'," +             // 原稿備考名
                    "   ApprovalStatusId = " + approvalStatusId + "," +    // 状態ID
                    "   UpdateUser = 'web'," +                              // 更新者
                    "   UpdateDate = GETDATE()" +                           // 更新日時
                    " WHERE Id = " + Id;

                return strSql;
            }

            /// <summary>
            /// IDを指定して配信セット情報を更新
            /// </summary>
            /// <param name="Id">ID</param>
            /// <param name="sendDate">配信日(YYYY/MM/DD HH:MM:SS)</param>
            /// <param name="emailCount">メール配信数</param>
            /// <param name="approvalStatus">次の状態ID</param>
            /// <returns></returns>
            public static String UpdateSendInfo(String Id, String sendDate, String emailCount, String approvalStatusId)
            {
                String strSql = "";
                strSql =
                    " UPDATE MailScheduleList SET" +
                    "   SendDate = " + sendDate + "," +         // 配信日
                    "   EmailCount = " + emailCount + ",";      // 配信数

                // ▼2015.01.30 y-kodera
                //   Forcastから自動反映するため必須チェックを外す
                //if (sendDate != "null" && emailCount != "null")
                //{
                    strSql = strSql + " ApprovalStatusId = " + 
                        approvalStatusId + ", ";                // 状態ID
                //}
                // ▲2015.01.30 y-kodera 

                strSql = strSql + 
                    "   UpdateUser = 'web'," +                  // 更新者
                    "   UpdateDate = GETDATE()" +               // 更新日時
                    " WHERE Id = " + Id;

                return strSql;
            }

            /// <summary>
            /// IDを指定してステータスを更新
            /// </summary>
            /// <param name="Id">ID</param>
            /// <param name="approvalStatusId">ステータス</param>
            /// <returns></returns>
            public static String UpdateStatus(String Id, String approvalStatusId)
            {
                String strSql = "";
                strSql =
                    " UPDATE MailScheduleList SET" +
                    "   ApprovalStatusId = " + approvalStatusId + "," + // ステータス
                    "   UpdateUser = 'web'," +                          // 更新者
                    "   UpdateDate = GETDATE()" +                       // 更新日時
                    " WHERE Id in (" + Id + ")";

                return strSql;
            }

            /// <summary>
            /// IDを指定してステータスを更新
            /// </summary>
            /// <param name="Id">ID</param>
            /// <param name="approvalStatusId">ステータス</param>
            /// <returns></returns>
            public static String LogicalDelete(String Id)
            {
                String strSql = "";
                strSql =
                    " UPDATE MailScheduleList SET" +
                    "   DeleteDate = GETDATE()," +              // 削除日
                    "   UpdateUser = 'web'," +                  // 更新者
                    "   UpdateDate = GETDATE()" +               // 更新日時
                    " WHERE Id in (" + Id + ")";

                return strSql;
            }

            /// <summary>
            /// 差し戻し
            /// </summary>
            /// <param name="Id">ID</param>
            /// <param name="approvalStatusId">ステータス</param>
            /// <param name="retKind">差し戻し種別</param>
            /// <returns></returns>
            public static String UpdateReturn(String Id, String approvalStatusId, int retKind)
            {
                String strSql = "";
                strSql =
                    " UPDATE MailScheduleList SET";

                // 原稿不備
                if (retKind == 1)
                {
                    strSql = strSql + " SubjectNote = '',";             // 原稿備考名
                }
                // 原稿不備
                else if (retKind == 2)
                {
                    strSql = strSql + " AddressName = ''," +            // アドレス帳名
                        "adbook = '',";                                 // アドレス帳コード
                }
                // 在庫なし
                else if (retKind == 3)
                {
                    strSql = strSql + " StockOutFlag = 1,";             // 在庫不足フラグ
                }
                // ページ不備
                else if (retKind == 4)
                {
                    strSql = strSql + " PageAvailableFlag = 1,";        // ページ不備フラグ
                }

                strSql = strSql +
                    "   ApprovalStatusId = " + approvalStatusId + "," + // ステータス
                    "   UpdateUser = 'web'," +                          // 更新者
                    "   UpdateDate = GETDATE()" +                       // 更新日時
                    " WHERE Id = " + Id;

                return strSql;
            }

        }

        /// <summary>
        /// プルダウンマスタクラス
        /// </summary>
        public class MailKindMaster
        {
            /// <summary>
            /// プルダウンリストを取得する
            /// </summary>
            /// <param name="approvalStatusName">プルダウン名</param>
            /// <returns></returns>
            public static String SelectText()
            {
                String strSql = "";
                strSql = strSql +
                    " SELECT KindId, KindName " +
                    " FROM MailKindMaster " +
                    " ORDER BY Sort";

                return strSql;
            }

            /// <summary>
            /// テキストから値を取得する
            /// </summary>
            /// <param name="kindName">テキスト</param>
            /// <returns></returns>
            public static String SelectValue(String kindName)
            {
                String strSql = "";
                strSql = strSql +
                    " SELECT KindId" +
                    " FROM MailKindMaster " +
                    " WHERE KindName = '" +
                    kindName + "'";

                return strSql;
            }
        }

        /// <summary>
        /// メール依頼クラス
        /// </summary>
        public class Request
        {

            /// <summary>
            /// メールリストSelect 最新1000件を取得
            /// </summary>
            /// <param name="requestFrom">依頼元</param>
            /// <param name="listName">リスト名</param>
            /// <param name="status">進捗状況 0:指定なし 1:未完了 2:抽出中</param>
            /// <returns></returns>
            public static String Select(String requestFrom, String listName, String status)
            {
                String strSql = "";
                strSql = strSql +
                    " SELECT TOP 1000 r.RequestNo as RequestNo, " +
                    "   r.RequestSubNo as RequestSubNo, " +
                    "   r.RequestFrom as RequestFrom, " +
                    "   r.MailKind as MailKind, " +
                    "   r.ListName as ListName, " +
                    "   r.EmailCount as EmailCount, " +
                    "   CONVERT ( VARCHAR, r.ExecuteDate, 111 ) as ExecuteDate, " +
                    "   s.StatusName as StatusName" +
                    " FROM Request AS r" +
                    " INNER JOIN StatusMaster AS s" +
                    "     ON s.StatusNo = r.StatusNo" +
                    " WHERE r.DeleteDate IS NULL";

                //メール依頼元が指定されている
                if (requestFrom.Length > 0)
                {
                    strSql = strSql +
                    " AND r.RequestFrom = '" + requestFrom + "'";
                }
                //リスト名称が指定されている
                if (listName.Length > 0)
                {
                    strSql = strSql +
                    " AND r.ListName LIKE '%" + listName + "%'";
                }
                //進捗状況が指定されている
                if (status == "1")
                {
                    strSql = strSql +
                    " AND r.StatusNo != 4 AND r.StatusNo != 5 ";
                }
                else if (status == "2")
                {
                    strSql = strSql +
                    " AND r.StatusNo = 3 ";
                }

                strSql = strSql +
                    " ORDER BY r.RequestNo DESC, r.RequestSubNo DESC";

                return strSql;
            }

            /// <summary>
            /// メールリストSelect（編集用）
            /// </summary>
            /// <param name="requestNo">管理番号</param>
            /// <param name="requestSubNo">管理番号枝番</param>
            /// <param name="requestFrom">依頼元</param>
            /// <returns></returns>
            public static String SelectForReqNo(String requestNo, String requestSubNo, String requestFrom)
            {
                String strSql = "";
                strSql = strSql +
                    " SELECT CONVERT ( VARCHAR, RequestDate, 111 ) as RequestDate," +
                    "   CONVERT ( VARCHAR, ExecuteDate, 111 ) as ExecuteDate, ListName," +
                    "   RequestFrom, MailKind, Note, SerialPackageNo, SerialPackageNoDel, " +
                    "   RmsLicenceId, RmsLicenceIdDel, Push, PushDel, " +
                    "   PushTool, PushToolDel, TargetDescription, RemoveDescription, SqlFormat " +
                    " FROM Request" +
                    " WHERE RequestNo = '" + requestNo + "'" +
                    " AND RequestSubNo = '" + requestSubNo + "'" +
                    " AND RequestFrom = '" + requestFrom + "'";

                return strSql;
            }

            /// <summary>
            /// 条件リストが使用済みかどうかを確認する
            /// </summary>
            /// <param name="serialPackageNo">条件リスト番号</param>
            /// <returns></returns>
            public static String SelectSerialPackage(String serialPackageNo)
            {
                String strSql = "";
                strSql = strSql +
                    " SELECT SerialPackageNo" +
                    " FROM Request" +
                    " WHERE SerialPackageNo = " +
                    serialPackageNo +
                    " OR SerialPackageNoDel = " +
                    serialPackageNo;

                return strSql;
            }

            /// <summary>
            /// 最新の条件リスト番号を取得
            /// </summary>
            /// <param name="requestFromValue">依頼元種別</param>
            /// <returns></returns>
            public static String SelectMaxNo(String requestFromKind)
            {
                String strSql = "";
                strSql = strSql +
                    " SELECT " +
                    "   MAX(RequestNo) as RequestNo " +
                    " FROM Request " +
                    " WHERE " +
                    "   RequestFrom = '" + requestFromKind + "'";

                return strSql;
            }

            /// <summary>
            /// かも除外リストSelect（システム手動抽出分から）
            /// </summary>
            /// <param name="mailSendType"></param>
            /// <param name="kamoDelDate"></param>
            /// <returns></returns>
            public static String SelectKamoDelList(int mailSendType, DateTime kamoDelDate)
            {
                String strSql;
                strSql =
                    " SELECT RequestNo, RequestSubNo, ListName, MailKind" +
                    " FROM Request";
                if (mailSendType == 0)
                {
                    strSql += " WHERE KamoDelDate = '" + kamoDelDate.ToString("yyyy/MM/dd") + "'";
                }
                else if (mailSendType == 1)
                {
                    strSql += " WHERE KamoPushDelDate = '" + kamoDelDate.ToString("yyyy/MM/dd") + "'";
                }

                strSql += "     AND RequestFrom = 'EC'";

                strSql += " ORDER BY RequestNo, RequestSubNo";

                return strSql;
            }

            /// <summary>
            /// リクエスト新規追加
            /// </summary>
            /// <param name="param">リクエストテーブルパラメータ</param>
            /// <returns></returns>
            public static String Insert(Parameter param)
            {
                String strSql;
                strSql =
                    " INSERT INTO Request VALUES(" +
                    param.RequestNo + "," +                // 管理番号
                    param.RequestSubNo + "," +             // 管理番号 枝番
                    "'" + param.RequestFrom + "'," +       // 依頼元
                    "'" + param.RequestDate + "'," +       // 依頼日
                    "'" + param.ExecuteDate + "'," +       // 抽出予定日（希望日）
                    "'" + param.ColumnsName + "'," +       // 差し込みタグ
                    "'" + param.SqlFormat + "'," +         // 差し込みフォーマット
                    "'" + param.ListName + "'," +          // リスト名
                    "'" + param.MailKind + "'," +          // Forcastのメール種別（メーカー/eSHOP/サポート）
                    "'" + param.TargetDescription + "'," + // 対象者の条件詳細
                    "'" + param.RemoveDescription + "'," + // 除外対象の条件詳細
                    "'" + param.Note + "'," +              // 備考
                    "'" + param.TableName + "'," +         // 対象者を格納するテーブル名
                    "     1," +                            // メールリスト進行度
                    "     0, " +                           // 件数
                    param.SerialPackageNo + "," +          // 対象条件リストID（指定なしの場合は-1）
                    param.SerialPackageNoDel + "," +       // 除外条件リストID（指定なしの場合は-1）
                    "'" + param.RmsLicenceId + "'," +      // 対象RMSライセンスID、複数ある場合は","区切り
                    "'" + param.RmsLicenceIdDel + "'," +   // 除外RMSライセンスID、複数ある場合は","区切り
                    "'" + param.Push + "'," +              // プッシュ元管理番号
                    "'" + param.PushDel + "'," +           // 除外リスト管理番号
                    "'" + param.PushTool + "'," +          // プッシュ元管理番号（NRI様ツール）
                    "'" + param.PushToolDel + "'," +       // 除外リスト管理番号（NRI様ツール）
                    param.KamoDelDate + "," +       // かも除外対象日（開始キャンペーン）
                    param.KamoPushDelDate + "," +   // かも除外対象日（終了キャンペーン）
                    "'" + param.BatchTableName + "'," +    // 特殊テーブル
                    "'" + param.BatchTableNameDel + "'," + // 除外特殊テーブル
                    "     NULL," +                         // 削除日
                    "    'web'," +                         // 作成者
                    "     GETDATE()," +                    // 作成日時
                    "    'web'," +                         // 更新者
                    "     GETDATE()" +                     // 更新日時
                    " )";

                return strSql;
            }

            /// <summary>
            /// リクエスト更新
            /// </summary>
            /// <param name="param">リクエストテーブルパラメータ</param>
            /// <returns></returns>
            public static String Update(Parameter param)
            {
                String strSql;
                strSql =
                    " UPDATE Request SET" +
                    "   RequestDate = '" + param.RequestDate + "'," +               // 依頼日
                    "   ExecuteDate = '" + param.ExecuteDate + "'," +               // 抽出予定日（希望日）
                    "   ColumnsName = '" + param.ColumnsName + "'," +               // 差し込みタグ
                    "   SqlFormat = '" + param.SqlFormat + "'," +                   // 差し込みフォーマット
                    "   ListName = '" + param.ListName + "'," +                     // リスト名
                    "   MailKind = '" + param.MailKind + "'," +                     // Forcastのメール種別（メーカー/eSHOP/サポート）
                    "   TargetDescription = '" + param.TargetDescription + "'," +   // 対象者の条件詳細
                    "   RemoveDescription = '" + param.RemoveDescription + "'," +   // 除外対象の条件詳細
                    "   Note = '" + param.Note + "'," +                             // 備考
                    "   TableName = '" + param.TableName + "'," +                   // 対象者を格納するテーブル名
                    "   SerialPackageNo = " + param.SerialPackageNo + "," +         // 対象条件リストID（指定なしの場合は-1）
                    "   SerialPackageNoDel = " + param.SerialPackageNoDel + "," +   // 除外条件リストID（指定なしの場合は-1）
                    "   RmsLicenceId = '" + param.RmsLicenceId + "'," +             // 対象RMSライセンスID、複数ある場合は","区切り
                    "   RmsLicenceIdDel = '" + param.RmsLicenceIdDel + "'," +       // 除外RMSライセンスID、複数ある場合は","区切り
                    "   Push = '" + param.Push + "'," +                             // プッシュ元管理番号
                    "   PushDel = '" + param.PushDel + "'," +                       // 除外リスト管理番号
                    "   PushTool = '" + param.PushTool + "'," +                     // プッシュ元管理番号（NRI様ツール）
                    "   PushToolDel = '" + param.PushToolDel + "'," +               // 除外リスト管理番号（NRI様ツール）
                    //"   KamoDelDate = " + param.KamoDelDate + "," +                 // かも除外対象日（開始キャンペーン）
                    //"   KamoPushDelDate = " + param.KamoPushDelDate + "," +         // かも除外対象日（終了キャンペーン）
                    //"   BatchTableName = '" + param.BatchTableName + "'," +         // 特殊テーブル
                    //"   BatchTableNameDel = '" + param.BatchTableNameDel + "'," +   // 除外特殊テーブル
                    "   UpdateUser = 'web'," +                                      // 更新者
                    "   UpdateDate = GETDATE()" +                                   // 更新日時
                    " WHERE RequestNo = " + param.RequestNo +
                    " AND RequestSubNo = " + param.RequestSubNo;

                return strSql;
            }

            /// <summary>
            /// かも除外日を登録(システム手動抽出メール)
            /// </summary>
            /// <param name="kamoDelDate"></param>
            /// <param name="requestNo"></param>
            /// <param name="requestSubNo"></param>
            /// <returns></returns>
            public static String UpdateKamoDelDate(int mailSendType, DateTime kamoDelDate, String requestNo, String requestSubNo)
            {
                String strKamoDelDate = "'" + kamoDelDate.ToString("yyyy/MM/dd") + "'";
                return UpdateKamoDelDate(mailSendType, strKamoDelDate, requestNo, requestSubNo);
            }

            /// <summary>
            /// かも除外日を削除(システム手動抽出メール)
            /// </summary>
            /// <param name="RequestNo"></param>
            /// <param name="requestSubNo"></param>
            /// <returns></returns>
            public static String DeleteKamoDelDate(int mailSendType, String requestNo, String requestSubNo)
            {
                return UpdateKamoDelDate(mailSendType, "Null", requestNo, requestSubNo);
            }

            private static String UpdateKamoDelDate(int mailSendType, String kamoDelDate, String requestNo, String requestSubNo)
            {
                String strSql;
                strSql =
                    " UPDATE Request";

                if (mailSendType == 0)
                {
                    strSql += " SET KamoDelDate = " + kamoDelDate;
                }
                else if (mailSendType == 1)
                {
                    strSql += " SET KamoPushDelDate = " + kamoDelDate;
                }

                strSql +=
                    " WHERE RequestNo = " + requestNo +
                    "     AND RequestSubNo = " + requestSubNo;

                return strSql;
            }
        }

        /// <summary>
        /// メール依頼クラス（かも除外対応）
        /// </summary>
        public class RequestKamoDel
        {
            /// <summary>
            /// かも除外リストSelect（NRI抽出ツールから）
            /// </summary>
            /// <param name="kamoDelDate"></param>
            /// <returns></returns>
            public static String Select(int mailSendType, DateTime kamoDelDate)
            {
                String strSql;
                strSql =
                    " SELECT DiscountId, ListName, MailKind" +
                    " FROM RequestKamoDel";
                if (mailSendType == 0)
                {
                    strSql += " WHERE KamoDelDate = '" + kamoDelDate.ToString("yyyy/MM/dd") + "'";
                }
                else if (mailSendType == 1)
                {
                    strSql += " WHERE KamoPushDelDate = '" + kamoDelDate.ToString("yyyy/MM/dd") + "'";
                }

                strSql += " ORDER BY DiscountId";

                return strSql;
            }


            /// <summary>
            /// かも除外リストInsert（NRI抽出ツールから）
            /// </summary>
            /// <param name="kamoDelDate"></param>
            /// <returns></returns>
            public static String Insert(int mailSendType, DateTime kamoDelDate,
                        String strDiscountId, String strListName, String strMailKind)
            {
                String strKamoDelDate = "Null";
                String strKamoPushDelDate = "Null";

                if (mailSendType == 0)
                {
                    strKamoDelDate = "'" + kamoDelDate.ToString("yyyy/MM/dd") + "'";
                    strKamoPushDelDate = "Null";
                }
                else if (mailSendType == 1)
                {
                    strKamoDelDate = "Null";
                    strKamoPushDelDate = "'" + kamoDelDate.ToString("yyyy/MM/dd") + "'";
                }

                String strSql;
                strSql =
                    " INSERT INTO RequestKamoDel (" +
                    "   DiscountId, ListName, MailKind, KamoDelDate, KamoPushDelDate" +
                    " )" +
                    " VALUES" +
                    " (" +
                    " '" + strDiscountId + "'," +
                    " '" + strListName.Replace("'", "’") + "'," +
                    " '" + strMailKind + "'," +
                    " " + strKamoDelDate + "," +
                    " " + strKamoPushDelDate +
                    " )";
                return strSql;
            }

            /// <summary>
            /// かも除外日を削除(NRIツール抽出メール)
            /// </summary>
            /// <returns></returns>
            public static String Delete(String strDiscountId)
            {
                String strSql;
                strSql =
                    " DELETE FROM RequestKamoDel" +
                    " WHERE DiscountId = " + strDiscountId;
                return strSql;
            }
        }

        /// <summary>
        /// メール依頼クラス（かも除外対応）
        /// </summary>
        public class RmsLicenceMaster
        {
            /// <summary>
            /// RMSライセンスリストを取得
            /// </summary>
            /// <param name="licenceName">リスト名</param>
            /// <returns></returns>
            public static String Select(String licenceName)
            {
                String strSql = "";
                strSql = strSql +
                    " SELECT " +
                    "   LicenceId, LicenceName " +
                    " FROM RmsLicenceMaster ";

                // ライセンス名が指定されている
                if (licenceName.Length > 0)
                {
                    strSql = strSql +
                    " WHERE LicenceName LIKE '%" + licenceName + "%' ";
                }

                strSql = strSql +
                    " ORDER BY Sort";

                return strSql;
            }
        }

        /// <summary>
        /// 条件リストクラス
        /// </summary>
        public class SerialPackageMaster
        {
            /// <summary>
            /// 条件リストリストを取得
            /// </summary>
            /// <param name="listName">リスト名</param>
            /// <param name="serialHead">シリアルヘッド名</param>
            /// <param name="packageKind">除外設定 0:除外含む 1:除外なし 2:除外のみ</param>
            /// <param name="delInfo">削除パッケージ設定 false:削除済み除外 true:削除済み含む</param>
            /// <returns></returns>
            public static String Select(String listName,
                String serialHead, int packageKind, Boolean delInfo)
            {
                String strSql = "";
                strSql = strSql +
                    " SELECT " +
                    "   SPM.SerialPackageNo as SerialPackageNo ," +
                    "   SPM.SerialPackageName as SerialPackageName, " +
                    "   SPM.UpdateDate as UpdateDate , SPM.Note as Note" +
                    " FROM SerialPackageMaster SPM";

                // 除外設定
                if (serialHead.Length > 0)
                {
                    strSql = strSql +
                    " INNER JOIN Serials S ON SPM.SerialPackageNo = S.SerialPackageNo";
                }

                strSql = strSql +
                    " WHERE";

                // 削除済みの条件リスト除外設定
                if (!delInfo)
                {
                    strSql = strSql +
                        " DeleteDate IS NULL " +
                        " AND";
                }

                // リスト名称が指定されている
                if (listName.Length > 0)
                {
                    strSql = strSql +
                    " SerialPackageName LIKE '%" + listName + "%' AND";
                }

                // シリアルヘッドが指定されている
                if (serialHead.Length > 0)
                {
                    strSql = strSql +
                    " S.SerialHead = '" + serialHead + "' AND";
                }

                // 除外設定
                if (packageKind != 0)
                {
                    strSql = strSql +
                    " PackageKind = " + packageKind;
                }

                // 最後にWHEREとANDがついている場合除外
                char[] charTrim = { 'A', 'N', 'D', 'W', 'H', 'E', 'R', ' ' };
                strSql = strSql.TrimEnd(charTrim);

                strSql = strSql +
                    " ORDER BY SerialPackageNo DESC, SerialPackageName DESC";

                return strSql;
            }

            /// <summary>
            /// 条件リスト番号に紐付く情報を取得
            /// </summary>
            /// <param name="serialPackageNo">条件リスト番号</param>
            /// <returns></returns>
            public static String Select(String serialPackageNo)
            {
                String strSql = "";
                strSql = strSql +
                    " SELECT " +
                    "   SerialPackageNo,SerialPackageName,Note,DeleteDate " +
                    " FROM SerialPackageMaster " +
                    " WHERE SerialPackageNo = " + serialPackageNo;

                return strSql;
            }

            /// <summary>
            /// 条件リスト名称を元に条件リスト番号を取得
            /// </summary>
            /// <param name="serialPackageName">条件リスト番号</param>
            /// <returns></returns>
            public static String SelectSerialPackageNo(String serialPackageName)
            {
                String strSql = "";
                strSql = strSql +
                    " SELECT " +
                    "   SerialPackageNo " +
                    " FROM SerialPackageMaster " +
                    " WHERE SerialPackageName = '" +
                    serialPackageName + "'";

                return strSql;
            }

            /// <summary>
            /// 最新の条件リスト番号を取得
            /// </summary>
            /// <returns></returns>
            public static String SelectMaxNo()
            {
                String strSql = "";
                strSql = strSql +
                    " SELECT " +
                    "   MAX(SerialPackageNo) as SerialPackageNo " +
                    " FROM SerialPackageMaster ";

                return strSql;
            }

            /// <summary>
            /// 条件リストリストを新規追加
            /// </summary>
            /// <param name="serialPackageNo">条件リスト番号</param>
            /// <param name="serialPackageName">条件リスト名</param>
            /// <param name="note">備考</param>
            /// <returns></returns>
            public static String Insert(int serialPackageNo, String serialPackageName, String note)
            {
                String strSql = "";
                strSql = strSql +
                    " INSERT " +
                    " INTO SerialPackageMaster VALUES ( " +
                    serialPackageNo +
                    "  , '" + serialPackageName + "'" +
                    "  , '" + note + "'" +
                    "  , 0 " +              // ソート
                    "  , 1 " +              // パッケージ種別
                    "  , null " +           // 削除日
                    "  , 'web' " +          // 作成者名
                    "  , GETDATE() " +    // 作成日
                    "  , 'web' " +          // 更新者名
                    "  , GETDATE() " +      // 更新日
                    " ) ";

                return strSql;
            }

            /// <summary>
            /// 条件リストリストを更新
            /// </summary>
            /// <param name="serialPackageNo">条件リスト番号</param>
            /// <param name="serialPackageName">条件リスト名</param>
            /// <param name="note">備考</param>
            /// <returns></returns>
            public static String Update(int serialPackageNo, String serialPackageName, String note)
            {
                String strSql = "";
                strSql = strSql +
                    " UPDATE " +
                    "   SerialPackageMaster" +
                    " SET " +
                    "   SerialPackageName = '" + serialPackageName + "' " +
                    " , Note = '" + note + "' " +
                    " , UpdateUser = 'web' " +
                    " , UpdateDate = GETDATE() " +
                    " WHERE SerialPackageNo = " + serialPackageNo;

                return strSql;
            }

            /// <summary>
            /// 条件リストリストを論理削除
            /// </summary>
            /// <param name="serialPackageNo">条件リスト番号</param>
            /// <param name="serialPackageName">条件リスト名</param>
            /// <param name="note">備考</param>
            /// <returns></returns>
            public static String LogicDelete(int serialPackageNo)
            {
                String strSql = "";
                strSql = strSql +
                    " UPDATE " +
                    "   SerialPackageMaster" +
                    " SET " +
                    "   DeleteDate = GETDATE() " +
                    " , UpdateUser = 'web' " +
                    " , UpdateDate = GETDATE() " +
                    " WHERE SerialPackageNo = " + serialPackageNo;

                return strSql;
            }
        }

        /// <summary>
        /// シリアルクラス
        /// </summary>
        public class Serials
        {
            /// <summary>
            /// 条件リストリストを取得
            /// </summary>
            /// <returns></returns>
            public static String Select(String serialPackageNo)
            {
                String strSql = "";
                strSql = strSql +
                    " SELECT " +
                    "   s.SerialHead as SerialHead, p.PRODUCT_CODE as ProductCode, p.PRODUCT_NAME as ProductName " +
                    " FROM Serials AS s " +
                    " INNER JOIN [eSHOP].[dbo].[EC_PRODUCT_MASTER] AS p " +
                    "     ON p.SERIAL_HEAD = s.SerialHead " +
                    " WHERE s.SerialPackageNo = " + serialPackageNo +
                    "     AND p.PRODUCT_NAME NOT LIKE '%【%' " +
                    " ORDER BY p.PRODUCT_CODE ";

                return strSql;
            }

            /// <summary>
            /// シリアルを削除
            /// </summary>
            /// <param name="serialPackageNo">条件リスト番号</param>
            /// <returns></returns>
            public static String Delete(int serialPackageNo)
            {
                String strSql = "";
                strSql = strSql +
                    " DELETE " +
                    " FROM [dbo].[Serials]" +
                    " WHERE SerialPackageNo = " +
                    serialPackageNo;

                return strSql;
            }

            /// <summary>
            /// シリアルを追加
            /// </summary>
            /// <param name="serialPackageNo">条件リスト番号</param>
            /// <param name="serialHead">シリアルヘッド</param>
            /// <returns></returns>
            public static String Insert(int serialPackageNo, String serialHead)
            {
                String strSql = "";
                strSql = strSql +
                    " INSERT " +
                    " INTO [dbo].[Serials] VALUES" +
                    "  ( " +
                    serialPackageNo +
                    " , '" + serialHead + "' " +
                    " )";

                return strSql;
            }
        }
    }

    #endregion

    #region SQLのWhere句を生成

    /// <summary>
    /// SQLのWhere句を生成する
    ///  カンマ区切り、改行コードで分割し、''で囲んで返す
    /// </summary>
    /// <param name="strList"></param>
    /// <returns></returns>
    private static String GetSqlWhereList(String strList)
    {

        String strWhere;

        if (strList.Length == 0)
        {
            strWhere = "";
        }
        else
        {
            strWhere = "";

            //行単位でループ
            foreach (String strLine in strList.Split(new String[] { System.Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries))
            {
                //カンマ単位でループ
                foreach (String str in strLine.Split(new String[] { "," }, StringSplitOptions.RemoveEmptyEntries))
                {
                    if (strWhere.Length > 0)
                    {
                        strWhere += ",";
                    }
                    strWhere += "'" + str.Trim() + "'";
                }
            }
        }

        return strWhere;
    }

    #endregion

}
