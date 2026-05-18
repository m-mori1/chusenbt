using System;
using System.Collections.Generic;
using System.Web;
using System.Net.Mail;
using System.Data;
using System.Data.Sql;
using System.Data.Odbc;


/// <summary>
/// SendMail の概要の説明です
/// </summary>
public class SendMail
{
    public static MailAddress fromMailAddr =
        new MailAddress("s-ikeda@sourcenext.com");//"no-reply@sourcenext.com");

	public SendMail()
	{
	}

    public static String FOOTER =
        "////////////////////////////////////////////////////////////<br>" +
        "※このアドレスには返信できませんのでご注意ください。</font>";

    #region スケジュール調整依頼メール送信

    /// <summary>
    /// スケジュール調整依頼メール送信
    /// </summary>
    /// <param name="SLDto">スケジュール情報</param>
    /// <param name="SMDto">メンバー情報</param>
    /// <return>送信結果表示用テキスト</return>
    //public static String SendScheduleReq(Sql.Schedule.ScheduleListEntity SLDto,
    //    Sql.Schedule.ScheduleMemberEntity SMDto, String OwnerName, String OwnerMailAddr)
    //{
    //    // メール新規作成
    //    MailMessage msg = new MailMessage();

    //    // HTML形式に設定
    //    msg.IsBodyHtml = true;

    //    //送信者
    //    msg.From = fromMailAddr;

    //    // To設定
    //    msg.To.Add(new MailAddress(SMDto.Email));

    //    //件名
    //    msg.Subject = "【依頼】幹事さん：" + SLDto.ScheduleName;

    //    //本文出力
    //    msg.Body = "<font style='font-size:10pt; font-family:ＭＳ ゴシック;'>" + SMDto.MemberName + "さん<br><br>" +
    //        "以下のイベントが登録されましたので、ご確認ください。<br><br>" +
    //        "<b>イベント名：</b><br>　" + SLDto.ScheduleName + "<br><br>" +
    //        "<b>幹事：</b><br>　" + OwnerName + " (" + OwnerMailAddr + ")<br><br>" +
    //        "<b>イベントメモ：</b><br>　" + SLDto.Memo.Replace("<br>", "<br>　").Replace("\r\n", "<br>　") + "<br><br>" +
    //        "<b>候補：</b><br>　" + SLDto.ScheduleDateList.Replace("\n", "<br>　") + "<br>" +
    //        "<b>回答期限：</b><br>　" + SLDto.LimitDate + "<br><br><br>";

    //    msg.Body = msg.Body +
    //        "以下のページから、あなたの出欠情報を登録してください。<br>" +
    //        "　" + Common.SERVER_NAME + "ScheduleEdit.aspx?ScheduleId=" + SLDto.ScheduleId +
    //        "&MemberId=" + SMDto.MemberId + "<br>" +
    //    "　<font color='red'>（※このURLはあなた専用のものです、大切に保管してください）</font><br><br>";

    //    msg.Body = msg.Body +
    //        "現在の各メンバーの登録状況は、以下から確認できます。<br>" +
    //        "　" + Common.SERVER_NAME + "ScheduleInfo.aspx?ScheduleId=" + SLDto.ScheduleId + 
    //        "&MemberId=" + SMDto.MemberId + "<br><br><br>";

    //    msg.Body = msg.Body + FOOTER;

    //    SmtpClient sc = new SmtpClient();

    //    //SMTPサーバーなどを設定する
    //    sc.Host = "mail-smtp.sourcenext.com";
    //    sc.Port = 25;
    //    sc.DeliveryMethod = SmtpDeliveryMethod.Network;

    //    //メッセージを送信
    //    sc.Send(msg);

    //    msg.Dispose();

    //    return "送信しました。";
    //}

    //#endregion

    //#region オーナー宛スケジュール表送信

    ///// <summary>
    ///// オーナー宛スケジュール表送信
    ///// </summary>
    ///// <param name="SLDto">スケジュール情報</param>
    ///// <param name="SMDto">メンバー情報</param>
    ///// <return>送信結果表示用テキスト</return>
    //public static String SendScheduleOwner(Sql.Schedule.ScheduleListEntity SLDto,
    //    Sql.Schedule.ScheduleMemberEntity SMDto)
    //{
    //    // メール新規作成
    //    MailMessage msg = new MailMessage();

    //    // HTML形式に設定
    //    msg.IsBodyHtml = true;

    //    //送信者
    //    msg.From = fromMailAddr;

    //    // To設定
    //    msg.To.Add(new MailAddress(SMDto.Email));

    //    //件名
    //    msg.Subject = "【連絡】幹事さん：" + SLDto.ScheduleName;

    //    //本文出力
    //    msg.Body = "<font style='font-size:10pt; font-family:ＭＳ ゴシック;'>" + SMDto.MemberName + "さん<br><br>" +
    //        "以下のイベント登録に成功しました。ご確認ください。<br><br>" +
    //        "<b>イベント名：</b><br>　" + SLDto.ScheduleName + "<br><br>" +
    //        "<b>イベントメモ：</b><br>　" + SLDto.Memo.Replace("<br>", "<br>　") + "<br><br>" +
    //        "<b>候補：</b><br>　" + SLDto.ScheduleDateList.Replace("\n", "<br>　") + "<br>" +
    //        "<b>回答期限：</b><br>　" + SLDto.LimitDate + "<br><br><br>";

    //    msg.Body = msg.Body +
    //        "現在の各メンバーの登録状況は、以下から確認できます。<br>" +
    //        "　" + Common.SERVER_NAME + "ScheduleInfo.aspx?ScheduleId=" + SLDto.ScheduleId + "<br><br><br>";

    //    msg.Body = msg.Body + FOOTER;

    //    SmtpClient sc = new SmtpClient();

    //    //SMTPサーバーなどを設定する
    //    sc.Host = "mail-smtp.sourcenext.com";
    //    sc.Port = 25;
    //    sc.DeliveryMethod = SmtpDeliveryMethod.Network;

    //    //メッセージを送信
    //    sc.Send(msg);

    //    msg.Dispose();

    //    return "送信しました。";
    //}

    //#endregion

    //#region オーナー宛スケジュール調整完了メール送信

    ///// <summary>
    ///// オーナー宛スケジュール調整完了メール送信
    ///// </summary>
    ///// <param name="SLDto">スケジュール情報</param>
    ///// <param name="SMDto">メンバー情報</param>
    ///// <return>送信結果表示用テキスト</return>
    //public static String SendCompNoticeOwner(Sql.Schedule.ScheduleListEntity SLDto,
    //    Sql.Schedule.ScheduleMemberEntity SMDto, String UpdateMemberName)
    //{
    //    // メール新規作成
    //    MailMessage msg = new MailMessage();

    //    // HTML形式に設定
    //    msg.IsBodyHtml = true;

    //    //送信者
    //    msg.From = fromMailAddr;

    //    // To設定
    //    msg.To.Add(new MailAddress(SMDto.Email));

    //    //件名
    //    msg.Subject = "【連絡】幹事さん：" + SLDto.ScheduleName;

    //    //本文出力
    //    msg.Body = "<font style='font-size:10pt; font-family:ＭＳ ゴシック;'>" + SMDto.MemberName + "さん<br><br>" +
    //        "以下のイベントについて、" + UpdateMemberName + "さんがスケジュールを更新しました。<br><br>" +
    //        "<b>イベント名：</b><br>　" + SLDto.ScheduleName + "<br><br>" +
    //        "<b>イベントメモ：</b><br>　" + SLDto.Memo.Replace("<br>", "<br>　") + "<br><br>" +
    //        "<b>候補：</b><br>　" + SLDto.ScheduleDateList.Replace("\n", "<br>　") + "<br>" +
    //        "<b>回答期限：</b><br>　" + SLDto.LimitDate + "<br><br><br>";

    //    msg.Body = msg.Body +
    //        "各メンバーの登録状況は、以下から確認できます。<br>" +
    //        "　" + Common.SERVER_NAME + "ScheduleInfo.aspx?ScheduleId=" + SLDto.ScheduleId + "<br><br><br>";

    //    msg.Body = msg.Body + FOOTER;

    //    SmtpClient sc = new SmtpClient();

    //    //SMTPサーバーなどを設定する
    //    sc.Host = "mail-smtp.sourcenext.com";
    //    sc.Port = 25;
    //    sc.DeliveryMethod = SmtpDeliveryMethod.Network;

    //    //メッセージを送信
    //    sc.Send(msg);

    //    msg.Dispose();

    //    return "送信しました。";
    //}

    //#endregion

    //#region スケジュール調整依頼メール再送信

    ///// <summary>
    ///// スケジュール調整依頼メール再送信
    ///// </summary>
    ///// <param name="SLDto">スケジュール情報</param>
    ///// <param name="SMDto">メンバー情報</param>
    ///// <return>送信結果表示用テキスト</return>
    //public static String ReSendScheduleReq(Sql.Schedule.ScheduleListEntity SLDto,
    //    Sql.Schedule.ScheduleMemberEntity SMDto)
    //{
    //    // メール新規作成
    //    MailMessage msg = new MailMessage();

    //    // HTML形式に設定
    //    msg.IsBodyHtml = true;

    //    //送信者
    //    msg.From = fromMailAddr;

    //    // To設定
    //    msg.To.Add(new MailAddress(SMDto.Email));

    //    //件名
    //    msg.Subject = "【依頼】幹事さん：" + SLDto.ScheduleName;

    //    //本文出力
    //    msg.Body = "<font style='font-size:10pt; font-family:ＭＳ ゴシック;'>" + SMDto.MemberName + "さん<br><br>" +
    //        "以下のイベントについて、まだ出欠の登録が終わっていないようです。<br>" +
    //        "急ぎ登録をお願いいたします。<br><br>" +
    //        "<b>イベント名：</b><br>　" + SLDto.ScheduleName + "<br><br>" +
    //        "<b>イベントメモ：</b><br>　" + SLDto.Memo.Replace("\n", "<br>　") + "<br><br>" +
    //        "<b>候補：</b><br>　" + SLDto.ScheduleDateList.Replace("\n", "<br>　") + "<br>" +
    //        "<b>回答期限：</b><br>　" + SLDto.LimitDate + "<br><br><br>";

    //    msg.Body = msg.Body +
    //        "以下のページから、あなたの出欠情報を登録してください。<br>" +
    //        "　" + Common.SERVER_NAME + "ScheduleEdit.aspx?ScheduleId=" + SLDto.ScheduleId +
    //        "&MemberId=" + SMDto.MemberId + "<br>" +
    //    "　<font color='red'>（※このURLはあなた専用のものです、大切に保管してください）</font><br><br>";

    //    msg.Body = msg.Body +
    //        "現在の各メンバーの登録状況は、以下から確認できます。<br>" +
    //        "　" + Common.SERVER_NAME + "ScheduleInfo.aspx?ScheduleId=" + SLDto.ScheduleId +
    //        "&MemberId=" + SMDto.MemberId + "<br><br><br>";

    //    msg.Body = msg.Body + FOOTER;

    //    SmtpClient sc = new SmtpClient();

    //    //SMTPサーバーなどを設定する
    //    sc.Host = "mail-smtp.sourcenext.com";
    //    sc.Port = 25;
    //    sc.DeliveryMethod = SmtpDeliveryMethod.Network;

    //    //メッセージを送信
    //    sc.Send(msg);

    //    msg.Dispose();

    //    return "送信しました。";
    //}

    #endregion
    
}
