using System;
using System.Net.Mail;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

/// <summary>
/// Summary description for ordermail
/// </summary>
public class CRMmail : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Realstring"].ToString());
 
    public void EnquiryToLeadMail(string name, string Email,string createdby)
    {

        SqlDataAdapter sda = new SqlDataAdapter("emaildetails '" + createdby + "','" + Session["contactid"].ToString() + "','" + Session["contactcode"].ToString() + "'", con);
        DataSet ds = new DataSet();
        sda.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {

            StringBuilder sbd = new StringBuilder();

            sbd.Append(@"<head>
    <meta http-equiv='Content-Type' content='text/html; charset=utf-8' />
    <title>Untitled Document</title>
    <style type='text/css'>
<!--
body {
	margin-left: 0px;
	margin-top: 0px;
	margin-right: 0px;
	margin-bottom: 0px;
}
-->
</style>
</head>
<body>
    <table width='630' border='0' cellspacing='0' cellpadding='0' style='font-family: Helvetica, Arial, Trebuchet MS, sans-serif'>
        <tr>
            <td>
                <table width='100%' border='0' cellspacing='0' cellpadding='0'>
                    <tr>
                        <td align='left' style='padding: 5px 16px;'>
                            <a rel='nofollow'>
                                <img src='http://103.241.146.22:55/Images/logo_mail.png' alt='Krishan Murari'></a>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table width='100%' style='border-collapse: collapse; border: 8px solid #ddd; border-bottom: none;
                    color: #666;' align='center' cellpadding='0' cellspacing='0'>
                    <tr>
                        <td align='center'>
                            <table width='100%' border='0' cellpadding='0' cellspacing='0'>
                                <tr>
                                    <td align='left'>
                                        <h2 style='font-size: 20px; color: #014D99; padding: 20px 0 10px 20px; margin: 0'>
                                            Thank You For Enquiry</h2>
                                    </td>
                                </tr>
                                <tr>
                                    <td align='center'>
                                        <img src=http://103.241.146.22:55/Images/title_line.png'>
                                    </td>
                                </tr>
                                <tr>
                                    <td style='padding: 20px 20px 10px;' align='left'>
                                        <p style='line-height: 20px; font-size: 13px; padding: 0 0 8px 0; margin: 0;'>
                                          Dear " + name + @"<br />
                                           <p>I would like to thank you for taking time out of your busy schedule to meet with me. I thoroughly enjoyed our conversation and took careful note of your requirements.
I believe very strongly that our company can provide you the level of service you expect and deserve so that we can establish a solid relationship with you.</p>
<br/>
<p> " + ds.Tables[1].Rows[0]["first_name"] + @" will try you again on " + ds.Tables[2].Rows[0]["call_date"] + " and you can always reach " + ds.Tables[1].Rows[0]["me"] + @" before at " + ds.Tables[1].Rows[0]["mobile"] + @".
     

</p>
</br>
I welcome the opportunity to be of service to you in any way whatsoever, and look forward to meeting with you again.
Thank you again for your time and consideration. Looking forward to the great opportunities together</p>. <br/>
<br/>

     
                                            
                                        </p>
                                        <div style='font-size: 13px; line-height: 17px;'>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <span>With Best Regards,</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <span>--------------------------------------</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>" + ds.Tables[0].Rows[0]["Name"].ToString() + @"</span></b> <span>| <b>" + ds.Tables[0].Rows[0]["Designation"].ToString() + @"</b>&nbsp;|&nbsp;
                                                    <b>Krishna Murari Infratech Pvt. Ltd.</b></span>
                                            </div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>Phone:</span></b> <span><span>&nbsp;+91-581-2511234, 2510648, " + ds.Tables[0].Rows[0]["mobile"].ToString() + @"&nbsp;</span>
                                                    <span style='font-weight: bold;'></span>&nbsp;<span style='color: rgb(112, 172, 237);'></b>&nbsp; </span></span>
                                            </div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>Email:</span></b><span>" + ds.Tables[0].Rows[0]["USER_NAME"].ToString() + @" | &nbsp;&nbsp;<b>URL: <a href='http://krishnamurari.net/'
                                                    target='_blank'>krishnamurari.net</a></b>&nbsp;&nbsp;&nbsp;</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>Address:</span></b><span>&nbsp;Teen Paani, Haldwani, Uttarakhand - 263139 | Tel. No. : 05946-246773,<br/> Mob:+91-750051111</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <span>--------------------------------------</span></div>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td bgcolor='#dddddd' style='padding: 8px 4px 2px;'>
                            <table width='100%' cellpadding='0' cellspacing='0'>
                                <tr>
                                    <td>
                                        <table width='100%' border='0' cellspacing='0' cellpadding='0'>
                                            <tr>
                                                <td width='74%'>
                                                    <p style='padding: 0 0 6px 0; margin: 0; font-size: 11px;'>
                                                        Contact <a rel='nofollow' style='color: #008abc;' href='mailto:care@krishnamurari.net'>
                                                            care@krishnamurari.net</a></p>
                                                    <p style='font-size: 11px; padding-bottom: 6px; margin: 0;'>
                                                        Visit <a rel='nofollow' target='_blank' href='http://krishnamurari.net/' style='color: #008abc;'>
                                                            http://krishnamurari.net/</a></p>
                                                </td>
                                                <td width='26%' align='right' valign='top' style='padding-top: 4px;'>
                                                    <table cellspacing='0' cellpadding='0' style='border-collapse: collapse; border-width: 0;'>
                                                        <tr>
                                                            <td valign='top' style='text-align: right;'>
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/fb.png' alt='Facebook' /></a>&nbsp;
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/tw.png' alt='Twitter' /></a>&nbsp;
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/li.png' alt='LinkedIn' /></a>&nbsp;
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/go.png' alt='Google Plus' /></a>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                        <p style='color: #333; font-size: 11px; margin: 0 0 5px 0;'>
                                            Teen Paani, Haldwani, Uttarakhand - 263139 | Tel. No. : 05946-246773, Mob:+91-7500511111
                                        </p>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>");


            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("care@krishnamurari.net");
                mail.To.Add(Email);
                mail.Bcc.Add("manoj@inventive.in");
                mail.Subject = "EnquiryToLead";
                mail.Body = sbd.ToString();
                mail.IsBodyHtml = true;
                mail.Priority = MailPriority.High;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "103.241.146.156"; //Host name
                smtp.Port = 25;
                //smtp.Credentials = new System.Net.NetworkCredential
                // ("Postmaster@DEFAULT", "harsh123456");
                smtp.Send(mail);
            }
            catch (Exception)
            {
                throw;
            }
        }
    
    }

    

    public void DirectLeadMail(string name, string Email,string createdby)
    {
        string g = Session["contactid"].ToString();
        string h = Session["contactcode"].ToString();
        SqlDataAdapter sda = new SqlDataAdapter("emaildetailsLead '" + createdby + "','" + Session["contactid"].ToString() + "','" + Session["contactcode"].ToString() + "'", con);
        DataSet ds = new DataSet();
        sda.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {

            StringBuilder sbd = new StringBuilder();

            sbd.Append(@"<head>
    <meta http-equiv='Content-Type' content='text/html; charset=utf-8' />
    <title>Untitled Document</title>
    <style type='text/css'>
<!--
body {
	margin-left: 0px;
	margin-top: 0px;
	margin-right: 0px;
	margin-bottom: 0px;
}
-->
</style>
</head>
<body>
    <table width='630' border='0' cellspacing='0' cellpadding='0' style='font-family: Helvetica, Arial, Trebuchet MS, sans-serif'>
        <tr>
            <td>
                <table width='100%' border='0' cellspacing='0' cellpadding='0'>
                    <tr>
                        <td align='left' style='padding: 5px 16px;'>
                            <a rel='nofollow'>
                                <img src='http://103.241.146.22:55/Images/logo_mail.png' alt='Krishan Murari'></a>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table width='100%' style='border-collapse: collapse; border: 8px solid #ddd; border-bottom: none;
                    color: #666;' align='center' cellpadding='0' cellspacing='0'>
                    <tr>
                        <td align='center'>
                            <table width='100%' border='0' cellpadding='0' cellspacing='0'>
                                <tr>
                                    <td align='left'>
                                        <h2 style='font-size: 20px; color: #014D99; padding: 20px 0 10px 20px; margin: 0'>
                                            Thank You For Enquiry</h2>
                                    </td>
                                </tr>
                                <tr>
                                    <td align='center'>
                                        <img src=http://103.241.146.22:55/Images/title_line.png'>
                                    </td>
                                </tr>
                                <tr>
                                    <td style='padding: 20px 20px 10px;' align='left'>
                                        <p style='line-height: 20px; font-size: 13px; padding: 0 0 8px 0; margin: 0;'>
                                          Dear " + name + @"<br />
                                           <p>I would like to thank you for taking time out of your busy schedule to meet with me. I thoroughly enjoyed our conversation and took careful note of your requirements.
I believe very strongly that our company can provide you the level of service you expect and deserve so that we can establish a solid relationship with you.</p>
<br/>
<p> " + ds.Tables[1].Rows[0]["first_name"] + @" will try you again on " + ds.Tables[2].Rows[0]["call_date"] + " and you can always reach " + ds.Tables[1].Rows[0]["me"] + @" before at " + ds.Tables[1].Rows[0]["mobile"] + @".
     

</p>
</br>
I welcome the opportunity to be of service to you in any way whatsoever, and look forward to meeting with you again.
Thank you again for your time and consideration. Looking forward to the great opportunities together</p>. <br/>
<br/>

     
                                            
                                        </p>
                                        <div style='font-size: 13px; line-height: 17px;'>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <span>With Best Regards,</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <span>--------------------------------------</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>" + ds.Tables[0].Rows[0]["Name"].ToString() + @"</span></b> <span>| <b>" + ds.Tables[0].Rows[0]["Designation"].ToString() + @"</b>&nbsp;|&nbsp;
                                                    <b>Krishna Murari Infratech Pvt. Ltd.</b></span>
                                            </div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>Phone:</span></b> <span><span>&nbsp;+91-581-2511234, 2510648, " + ds.Tables[0].Rows[0]["mobile"].ToString() + @"&nbsp;</span>
                                                    <span style='font-weight: bold;'></span>&nbsp;<span style='color: rgb(112, 172, 237);'></b>&nbsp; </span></span>
                                            </div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>Email:</span></b><span>" + ds.Tables[0].Rows[0]["USER_NAME"].ToString() + @" | &nbsp;&nbsp;<b>URL: <a href='http://krishnamurari.net/'
                                                    target='_blank'>krishnamurari.net</a></b>&nbsp;&nbsp;&nbsp;</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>Address:</span></b><span>&nbsp;Teen Paani, Haldwani, Uttarakhand - 263139 | Tel. No. : 05946-246773,<br/> Mob:+91-750051111</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <span>--------------------------------------</span></div>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td bgcolor='#dddddd' style='padding: 8px 4px 2px;'>
                            <table width='100%' cellpadding='0' cellspacing='0'>
                                <tr>
                                    <td>
                                        <table width='100%' border='0' cellspacing='0' cellpadding='0'>
                                            <tr>
                                                <td width='74%'>
                                                    <p style='padding: 0 0 6px 0; margin: 0; font-size: 11px;'>
                                                        Contact <a rel='nofollow' style='color: #008abc;' href='mailto:care@krishnamurari.net'>
                                                            care@krishnamurari.net</a></p>
                                                    <p style='font-size: 11px; padding-bottom: 6px; margin: 0;'>
                                                        Visit <a rel='nofollow' target='_blank' href='http://krishnamurari.net/' style='color: #008abc;'>
                                                            http://krishnamurari.net/</a></p>
                                                </td>
                                                <td width='26%' align='right' valign='top' style='padding-top: 4px;'>
                                                    <table cellspacing='0' cellpadding='0' style='border-collapse: collapse; border-width: 0;'>
                                                        <tr>
                                                            <td valign='top' style='text-align: right;'>
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/fb.png' alt='Facebook' /></a>&nbsp;
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/tw.png' alt='Twitter' /></a>&nbsp;
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/li.png' alt='LinkedIn' /></a>&nbsp;
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/go.png' alt='Google Plus' /></a>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                        <p style='color: #333; font-size: 11px; margin: 0 0 5px 0;'>
                                            Teen Paani, Haldwani, Uttarakhand - 263139 | Tel. No. : 05946-246773, Mob:+91-7500511111
                                        </p>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>");


            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("care@krishnamurari.net");
                mail.To.Add(Email);
                mail.Bcc.Add("sakshi@inventive.in");
                mail.Subject = "Lead";
                mail.Body = sbd.ToString();
                mail.IsBodyHtml = true;
                mail.Priority = MailPriority.High;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "103.241.146.156"; //Host name
                smtp.Port = 25;
                //smtp.Credentials = new System.Net.NetworkCredential
                // ("Postmaster@DEFAULT", "harsh123456");
                smtp.Send(mail);
            }
            catch (Exception)
            {
                throw;
            }
        }

    }

    public void EnquiryToLeadMailClosing(string name, string Email, string createdby)
    {

        SqlDataAdapter sda = new SqlDataAdapter("emaildetails '" + Session["login"].ToString() + "'", con);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {

            StringBuilder sbd = new StringBuilder();

            sbd.Append(@"<head>
    <meta http-equiv='Content-Type' content='text/html; charset=utf-8' />
    <title>Untitled Document</title>
    <style type='text/css'>
<!--
body {
	margin-left: 0px;
	margin-top: 0px;
	margin-right: 0px;
	margin-bottom: 0px;
}
-->
</style>
</head>
<body>
    <table width='630' border='0' cellspacing='0' cellpadding='0' style='font-family: Helvetica, Arial, Trebuchet MS, sans-serif'>
        <tr>
            <td>
                <table width='100%' border='0' cellspacing='0' cellpadding='0'>
                    <tr>
                        <td align='left' style='padding: 5px 16px;'>
                            <a rel='nofollow'>
                                <img src='http://103.241.146.22:55/Images/logo_mail.png' alt='Krishan Murari'></a>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table width='100%' style='border-collapse: collapse; border: 8px solid #ddd; border-bottom: none;
                    color: #666;' align='center' cellpadding='0' cellspacing='0'>
                    <tr>
                        <td align='center'>
                            <table width='100%' border='0' cellpadding='0' cellspacing='0'>
                                <tr>
                                    <td align='left'>
                                        <h2 style='font-size: 20px; color: #014D99; padding: 20px 0 10px 20px; margin: 0'>
                                            Thank You For Your Enquiry</h2>
                                    </td>
                                </tr>
                                <tr>
                                    <td align='center'>
                                        <img src=http://103.241.146.22:55/Images/title_line.png'>
                                    </td>
                                </tr>
                                <tr>
                                    <td style='padding: 20px 20px 10px;' align='left'>
                                        <p style='line-height: 20px; font-size: 13px; padding: 0 0 8px 0; margin: 0;'>
                                           " + name + @"<br />
                                           <p>I would like to thank you for taking time out of your busy schedule to meet with me. I thoroughly enjoyed our conversation and took careful note of your requirements.
I believe very strongly that Krishna Murari can provide you the level of service you expect and deserve so that we can establish a solid relationship with you.</p>
<p>
I welcome the opportunity to be of service to you in any way whatsoever, and look forward to meeting with you again.
Thank you again for your time and consideration. Looking forward to the great opportunities together</p>. <br/>
<br/>

     
                                            
                                        </p>
                                        <div style='font-size: 13px; line-height: 17px;'>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <span>With Best Regards,</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <span>--------------------------------------</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>" + dt.Rows[0]["Name"].ToString() + @"</span></b> <span>| <b>" + dt.Rows[0]["Designation"].ToString() + @"</b>&nbsp;|&nbsp;
                                                    <b>Krishna Murari Infratech Pvt. Ltd.</b></span>
                                            </div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>Phone:</span></b> <span><span>&nbsp;+91-581-2511234, 2510648, " + dt.Rows[0]["mobile"].ToString() + @"&nbsp;</span>
                                                    <span style='font-weight: bold;'></span>&nbsp;<span style='color: rgb(112, 172, 237);'></b>&nbsp; </span></span>
                                            </div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>Email:</span></b><span>" + dt.Rows[0]["USER_NAME"].ToString() + @" | &nbsp;&nbsp;<b>URL: <a href='http://krishnamurari.net/'
                                                    target='_blank'>krishnamurari.net</a></b>&nbsp;&nbsp;&nbsp;</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>Address:</span></b><span>&nbsp;Teen Paani, Haldwani, Uttarakhand - 263139 | Tel. No. : 05946-246773,</br> Mob:+91-750051111</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <span>--------------------------------------</span></div>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td bgcolor='#dddddd' style='padding: 8px 4px 2px;'>
                            <table width='100%' cellpadding='0' cellspacing='0'>
                                <tr>
                                    <td>
                                        <table width='100%' border='0' cellspacing='0' cellpadding='0'>
                                            <tr>
                                                <td width='74%'>
                                                    <p style='padding: 0 0 6px 0; margin: 0; font-size: 11px;'>
                                                        Contact <a rel='nofollow' style='color: #008abc;' href='mailto:care@krishnamurari.net'>
                                                            care@krishnamurari.net</a></p>
                                                    <p style='font-size: 11px; padding-bottom: 6px; margin: 0;'>
                                                        Visit <a rel='nofollow' target='_blank' href='http://krishnamurari.net/' style='color: #008abc;'>
                                                            http://krishnamurari.net/</a></p>
                                                </td>
                                                <td width='26%' align='right' valign='top' style='padding-top: 4px;'>
                                                    <table cellspacing='0' cellpadding='0' style='border-collapse: collapse; border-width: 0;'>
                                                        <tr>
                                                            <td valign='top' style='text-align: right;'>
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/fb.png' alt='Facebook' /></a>&nbsp;
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/tw.png' alt='Twitter' /></a>&nbsp;
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/li.png' alt='LinkedIn' /></a>&nbsp;
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/go.png' alt='Google Plus' /></a>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                        <p style='color: #333; font-size: 11px; margin: 0 0 5px 0;'>
                                            Teen Paani, Haldwani, Uttarakhand - 263139 | Tel. No. : 05946-246773, Mob:+91-7500511111
                                        </p>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>");


            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("care@krishnamurari.net");
                mail.To.Add(Email);
                mail.Bcc.Add("manoj@inventive.in");
                mail.Subject = "EnquiryToLead";
                mail.Body = sbd.ToString();
                mail.IsBodyHtml = true;
                mail.Priority = MailPriority.High;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "103.241.146.156"; //Host name
                smtp.Port = 25;
                //smtp.Credentials = new System.Net.NetworkCredential
                // ("Postmaster@DEFAULT", "harsh123456");
                smtp.Send(mail);
            }
            catch (Exception)
            {
                throw;
            }
        }

    }

    public void EnquiryToLeadMailNotqualified(string name, string Email, string createdby)
    {

        SqlDataAdapter sda = new SqlDataAdapter("emaildetails '" + Session["login"].ToString() + "'", con);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {

            StringBuilder sbd = new StringBuilder();

            sbd.Append(@"<head>
    <meta http-equiv='Content-Type' content='text/html; charset=utf-8' />
    <title>Untitled Document</title>
    <style type='text/css'>
<!--
body {
	margin-left: 0px;
	margin-top: 0px;
	margin-right: 0px;
	margin-bottom: 0px;
}
-->
</style>
</head>
<body>
    <table width='630' border='0' cellspacing='0' cellpadding='0' style='font-family: Helvetica, Arial, Trebuchet MS, sans-serif'>
        <tr>
            <td>
                <table width='100%' border='0' cellspacing='0' cellpadding='0'>
                    <tr>
                        <td align='left' style='padding: 5px 16px;'>
                            <a rel='nofollow'>
                                <img src='http://103.241.146.22:55/Images/logo_mail.png' alt='Krishan Murari'></a>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table width='100%' style='border-collapse: collapse; border: 8px solid #ddd; border-bottom: none;
                    color: #666;' align='center' cellpadding='0' cellspacing='0'>
                    <tr>
                        <td align='center'>
                            <table width='100%' border='0' cellpadding='0' cellspacing='0'>
                                <tr>
                                    <td align='left'>
                                        <h2 style='font-size: 20px; color: #014D99; padding: 20px 0 10px 20px; margin: 0'>
                                            Thank You For Your Enquiry</h2>
                                    </td>
                                </tr>
                                <tr>
                                    <td align='center'>
                                        <img src=http://103.241.146.22:55/Images/title_line.png'>
                                    </td>
                                </tr>
                                <tr>
                                    <td style='padding: 20px 20px 10px;' align='left'>
                                        <p style='line-height: 20px; font-size: 13px; padding: 0 0 8px 0; margin: 0;'>
                                           " + name + @"<br />
                                           <p>I would like to thank you for taking time out of your busy schedule to meet with me. I thoroughly enjoyed our conversation and took careful note of your requirements.
I believe very strongly that Krishna Murari can provide you the level of service you expect and deserve so that we can establish a solid relationship with you.</p>
<p>
I welcome the opportunity to be of service to you in any way whatsoever, and look forward to meeting with you again.
Thank you again for your time and consideration. Looking forward to the great opportunities together</p>. <br/>
<br/>

     
                                            
                                        </p>
                                        <div style='font-size: 13px; line-height: 17px;'>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <span>With Best Regards,</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <span>--------------------------------------</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>" + dt.Rows[0]["Name"].ToString() + @"</span></b> <span>| <b>" + dt.Rows[0]["Designation"].ToString() + @"</b>&nbsp;|&nbsp;
                                                    <b>Krishna Murari Infratech Pvt. Ltd.</b></span>
                                            </div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>Phone:</span></b> <span><span>&nbsp;+91-581-2511234, 2510648, " + dt.Rows[0]["mobile"].ToString() + @"&nbsp;</span>
                                                    <span style='font-weight: bold;'></span>&nbsp;<span style='color: rgb(112, 172, 237);'></b>&nbsp; </span></span>
                                            </div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>Email:</span></b><span>" + dt.Rows[0]["USER_NAME"].ToString() + @" | &nbsp;&nbsp;<b>URL: <a href='http://krishnamurari.net/'
                                                    target='_blank'>krishnamurari.net</a></b>&nbsp;&nbsp;&nbsp;</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>Address:</span></b><span>&nbsp;Teen Paani, Haldwani, Uttarakhand - 263139 | Tel. No. : 05946-246773,</br> Mob:+91-750051111</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <span>--------------------------------------</span></div>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td bgcolor='#dddddd' style='padding: 8px 4px 2px;'>
                            <table width='100%' cellpadding='0' cellspacing='0'>
                                <tr>
                                    <td>
                                        <table width='100%' border='0' cellspacing='0' cellpadding='0'>
                                            <tr>
                                                <td width='74%'>
                                                    <p style='padding: 0 0 6px 0; margin: 0; font-size: 11px;'>
                                                        Contact <a rel='nofollow' style='color: #008abc;' href='mailto:care@krishnamurari.net'>
                                                            care@krishnamurari.net</a></p>
                                                    <p style='font-size: 11px; padding-bottom: 6px; margin: 0;'>
                                                        Visit <a rel='nofollow' target='_blank' href='http://krishnamurari.net/' style='color: #008abc;'>
                                                            http://krishnamurari.net/</a></p>
                                                </td>
                                                <td width='26%' align='right' valign='top' style='padding-top: 4px;'>
                                                    <table cellspacing='0' cellpadding='0' style='border-collapse: collapse; border-width: 0;'>
                                                        <tr>
                                                            <td valign='top' style='text-align: right;'>
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/fb.png' alt='Facebook' /></a>&nbsp;
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/tw.png' alt='Twitter' /></a>&nbsp;
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/li.png' alt='LinkedIn' /></a>&nbsp;
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/go.png' alt='Google Plus' /></a>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                        <p style='color: #333; font-size: 11px; margin: 0 0 5px 0;'>
                                            Teen Paani, Haldwani, Uttarakhand - 263139 | Tel. No. : 05946-246773, Mob:+91-7500511111
                                        </p>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>");


            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("care@krishnamurari.net");
                mail.To.Add(Email);
                mail.Bcc.Add("manoj@inventive.in");
                mail.Subject = "EnquiryToLead";
                mail.Body = sbd.ToString();
                mail.IsBodyHtml = true;
                mail.Priority = MailPriority.High;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "103.241.146.156"; //Host name
                smtp.Port = 25;
                //smtp.Credentials = new System.Net.NetworkCredential
                // ("Postmaster@DEFAULT", "harsh123456");
                smtp.Send(mail);
            }
            catch (Exception)
            {
                throw;
            }
        }

    }

    public void EnquiryToLeadMailCall(string name, string Email, string createdby)
    {

        SqlDataAdapter sda = new SqlDataAdapter("emaildetails '" + Session["login"].ToString() + "'", con);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {

            StringBuilder sbd = new StringBuilder();

            sbd.Append(@"<head>
    <meta http-equiv='Content-Type' content='text/html; charset=utf-8' />
    <title>Untitled Document</title>
    <style type='text/css'>
<!--
body {
	margin-left: 0px;
	margin-top: 0px;
	margin-right: 0px;
	margin-bottom: 0px;
}
-->
</style>
</head>
<body>
    <table width='630' border='0' cellspacing='0' cellpadding='0' style='font-family: Helvetica, Arial, Trebuchet MS, sans-serif'>
        <tr>
            <td>
                <table width='100%' border='0' cellspacing='0' cellpadding='0'>
                    <tr>
                        <td align='left' style='padding: 5px 16px;'>
                            <a rel='nofollow'>
                                <img src='http://103.241.146.22:55/Images/logo_mail.png' alt='Krishan Murari'></a>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table width='100%' style='border-collapse: collapse; border: 8px solid #ddd; border-bottom: none;
                    color: #666;' align='center' cellpadding='0' cellspacing='0'>
                    <tr>
                        <td align='center'>
                            <table width='100%' border='0' cellpadding='0' cellspacing='0'>
                                <tr>
                                    <td align='left'>
                                        <h2 style='font-size: 20px; color: #014D99; padding: 20px 0 10px 20px; margin: 0'>
                                            Thank You For Your Enquiry</h2>
                                    </td>
                                </tr>
                                <tr>
                                    <td align='center'>
                                        <img src=http://103.241.146.22:55/Images/title_line.png'>
                                    </td>
                                </tr>
                                <tr>
                                    <td style='padding: 20px 20px 10px;' align='left'>
                                        <p style='line-height: 20px; font-size: 13px; padding: 0 0 8px 0; margin: 0;'>
                                           " + name + @"<br />
                                           <p>I would like to thank you for taking time out of your busy schedule to meet with me. I thoroughly enjoyed our conversation and took careful note of your requirements.
I believe very strongly that Krishna Murari can provide you the level of service you expect and deserve so that we can establish a solid relationship with you.</p>
<p>
I welcome the opportunity to be of service to you in any way whatsoever, and look forward to meeting with you again.
Thank you again for your time and consideration. Looking forward to the great opportunities together</p>. <br/>
<br/>

     
                                            
                                        </p>
                                        <div style='font-size: 13px; line-height: 17px;'>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <span>With Best Regards,</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <span>--------------------------------------</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>" + dt.Rows[0]["Name"].ToString() + @"</span></b> <span>| <b>" + dt.Rows[0]["Designation"].ToString() + @"</b>&nbsp;|&nbsp;
                                                    <b>Krishna Murari Infratech Pvt. Ltd.</b></span>
                                            </div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>Phone:</span></b> <span><span>&nbsp;+91-581-2511234, 2510648, " + dt.Rows[0]["mobile"].ToString() + @"&nbsp;</span>
                                                    <span style='font-weight: bold;'></span>&nbsp;<span style='color: rgb(112, 172, 237);'></b>&nbsp; </span></span>
                                            </div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>Email:</span></b><span>" + dt.Rows[0]["USER_NAME"].ToString() + @" | &nbsp;&nbsp;<b>URL: <a href='http://krishnamurari.net/'
                                                    target='_blank'>krishnamurari.net</a></b>&nbsp;&nbsp;&nbsp;</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>Address:</span></b><span>&nbsp;Teen Paani, Haldwani, Uttarakhand - 263139 | Tel. No. : 05946-246773,</br> Mob:+91-750051111</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <span>--------------------------------------</span></div>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td bgcolor='#dddddd' style='padding: 8px 4px 2px;'>
                            <table width='100%' cellpadding='0' cellspacing='0'>
                                <tr>
                                    <td>
                                        <table width='100%' border='0' cellspacing='0' cellpadding='0'>
                                            <tr>
                                                <td width='74%'>
                                                    <p style='padding: 0 0 6px 0; margin: 0; font-size: 11px;'>
                                                        Contact <a rel='nofollow' style='color: #008abc;' href='mailto:care@krishnamurari.net'>
                                                            care@krishnamurari.net</a></p>
                                                    <p style='font-size: 11px; padding-bottom: 6px; margin: 0;'>
                                                        Visit <a rel='nofollow' target='_blank' href='http://krishnamurari.net/' style='color: #008abc;'>
                                                            http://krishnamurari.net/</a></p>
                                                </td>
                                                <td width='26%' align='right' valign='top' style='padding-top: 4px;'>
                                                    <table cellspacing='0' cellpadding='0' style='border-collapse: collapse; border-width: 0;'>
                                                        <tr>
                                                            <td valign='top' style='text-align: right;'>
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/fb.png' alt='Facebook' /></a>&nbsp;
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/tw.png' alt='Twitter' /></a>&nbsp;
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/li.png' alt='LinkedIn' /></a>&nbsp;
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/go.png' alt='Google Plus' /></a>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                        <p style='color: #333; font-size: 11px; margin: 0 0 5px 0;'>
                                            Teen Paani, Haldwani, Uttarakhand - 263139 | Tel. No. : 05946-246773, Mob:+91-7500511111
                                        </p>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>");


            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("care@krishnamurari.net");
                mail.To.Add(Email);
                mail.Bcc.Add("manoj@inventive.in");
                mail.Subject = "EnquiryToLead";
                mail.Body = sbd.ToString();
                mail.IsBodyHtml = true;
                mail.Priority = MailPriority.High;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "103.241.146.156"; //Host name
                smtp.Port = 25;
                //smtp.Credentials = new System.Net.NetworkCredential
                // ("Postmaster@DEFAULT", "harsh123456");
                smtp.Send(mail);
            }
            catch (Exception)
            {
                throw;
            }
        }

    }

    public void EnquiryToLeadMailMeeting(string name, string Email, string createdby)
    {

        SqlDataAdapter sda = new SqlDataAdapter("emaildetails '" + Session["login"].ToString() + "'", con);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {

            StringBuilder sbd = new StringBuilder();

            sbd.Append(@"<head>
    <meta http-equiv='Content-Type' content='text/html; charset=utf-8' />
    <title>Untitled Document</title>
    <style type='text/css'>
<!--
body {
	margin-left: 0px;
	margin-top: 0px;
	margin-right: 0px;
	margin-bottom: 0px;
}
-->
</style>
</head>
<body>
    <table width='630' border='0' cellspacing='0' cellpadding='0' style='font-family: Helvetica, Arial, Trebuchet MS, sans-serif'>
        <tr>
            <td>
                <table width='100%' border='0' cellspacing='0' cellpadding='0'>
                    <tr>
                        <td align='left' style='padding: 5px 16px;'>
                            <a rel='nofollow'>
                                <img src='http://103.241.146.22:55/Images/logo_mail.png' alt='Krishan Murari'></a>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table width='100%' style='border-collapse: collapse; border: 8px solid #ddd; border-bottom: none;
                    color: #666;' align='center' cellpadding='0' cellspacing='0'>
                    <tr>
                        <td align='center'>
                            <table width='100%' border='0' cellpadding='0' cellspacing='0'>
                                <tr>
                                    <td align='left'>
                                        <h2 style='font-size: 20px; color: #014D99; padding: 20px 0 10px 20px; margin: 0'>
                                            Thank You For Your Enquiry</h2>
                                    </td>
                                </tr>
                                <tr>
                                    <td align='center'>
                                        <img src=http://103.241.146.22:55/Images/title_line.png'>
                                    </td>
                                </tr>
                                <tr>
                                    <td style='padding: 20px 20px 10px;' align='left'>
                                        <p style='line-height: 20px; font-size: 13px; padding: 0 0 8px 0; margin: 0;'>
                                           " + name + @"<br />
                                           <p>I would like to thank you for taking time out of your busy schedule to meet with me. I thoroughly enjoyed our conversation and took careful note of your requirements.
I believe very strongly that Krishna Murari can provide you the level of service you expect and deserve so that we can establish a solid relationship with you.</p>
<p>
I welcome the opportunity to be of service to you in any way whatsoever, and look forward to meeting with you again.
Thank you again for your time and consideration. Looking forward to the great opportunities together</p>. <br/>
<br/>

     
                                            
                                        </p>
                                        <div style='font-size: 13px; line-height: 17px;'>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <span>With Best Regards,</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <span>--------------------------------------</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>" + dt.Rows[0]["Name"].ToString() + @"</span></b> <span>| <b>" + dt.Rows[0]["Designation"].ToString() + @"</b>&nbsp;|&nbsp;
                                                    <b>Krishna Murari Infratech Pvt. Ltd.</b></span>
                                            </div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>Phone:</span></b> <span><span>&nbsp;+91-581-2511234, 2510648, " + dt.Rows[0]["mobile"].ToString() + @"&nbsp;</span>
                                                    <span style='font-weight: bold;'></span>&nbsp;<span style='color: rgb(112, 172, 237);'></b>&nbsp; </span></span>
                                            </div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>Email:</span></b><span>" + dt.Rows[0]["USER_NAME"].ToString() + @" | &nbsp;&nbsp;<b>URL: <a href='http://krishnamurari.net/'
                                                    target='_blank'>krishnamurari.net</a></b>&nbsp;&nbsp;&nbsp;</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>Address:</span></b><span>&nbsp;Teen Paani, Haldwani, Uttarakhand - 263139 | Tel. No. : 05946-246773,</br> Mob:+91-750051111</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <span>--------------------------------------</span></div>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td bgcolor='#dddddd' style='padding: 8px 4px 2px;'>
                            <table width='100%' cellpadding='0' cellspacing='0'>
                                <tr>
                                    <td>
                                        <table width='100%' border='0' cellspacing='0' cellpadding='0'>
                                            <tr>
                                                <td width='74%'>
                                                    <p style='padding: 0 0 6px 0; margin: 0; font-size: 11px;'>
                                                        Contact <a rel='nofollow' style='color: #008abc;' href='mailto:care@krishnamurari.net'>
                                                            care@krishnamurari.net</a></p>
                                                    <p style='font-size: 11px; padding-bottom: 6px; margin: 0;'>
                                                        Visit <a rel='nofollow' target='_blank' href='http://krishnamurari.net/' style='color: #008abc;'>
                                                            http://krishnamurari.net/</a></p>
                                                </td>
                                                <td width='26%' align='right' valign='top' style='padding-top: 4px;'>
                                                    <table cellspacing='0' cellpadding='0' style='border-collapse: collapse; border-width: 0;'>
                                                        <tr>
                                                            <td valign='top' style='text-align: right;'>
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/fb.png' alt='Facebook' /></a>&nbsp;
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/tw.png' alt='Twitter' /></a>&nbsp;
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/li.png' alt='LinkedIn' /></a>&nbsp;
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/go.png' alt='Google Plus' /></a>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                        <p style='color: #333; font-size: 11px; margin: 0 0 5px 0;'>
                                            Teen Paani, Haldwani, Uttarakhand - 263139 | Tel. No. : 05946-246773, Mob:+91-7500511111
                                        </p>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>");


            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("care@krishnamurari.net");
                mail.To.Add(Email);
                mail.Bcc.Add("manoj@inventive.in");
                mail.Subject = "EnquiryToLead";
                mail.Body = sbd.ToString();
                mail.IsBodyHtml = true;
                mail.Priority = MailPriority.High;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "103.241.146.156"; //Host name
                smtp.Port = 25;
                //smtp.Credentials = new System.Net.NetworkCredential
                // ("Postmaster@DEFAULT", "harsh123456");
                smtp.Send(mail);
            }
            catch (Exception)
            {
                throw;
            }
        }

    }

    public void EnquiryToLeadMailPraposal(string name, string Email, string createdby)
    {

        SqlDataAdapter sda = new SqlDataAdapter("emaildetails '" + Session["login"].ToString() + "'", con);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {

            StringBuilder sbd = new StringBuilder();

            sbd.Append(@"<head>
    <meta http-equiv='Content-Type' content='text/html; charset=utf-8' />
    <title>Untitled Document</title>
    <style type='text/css'>
<!--
body {
	margin-left: 0px;
	margin-top: 0px;
	margin-right: 0px;
	margin-bottom: 0px;
}
-->
</style>
</head>
<body>
    <table width='630' border='0' cellspacing='0' cellpadding='0' style='font-family: Helvetica, Arial, Trebuchet MS, sans-serif'>
        <tr>
            <td>
                <table width='100%' border='0' cellspacing='0' cellpadding='0'>
                    <tr>
                        <td align='left' style='padding: 5px 16px;'>
                            <a rel='nofollow'>
                                <img src='http://103.241.146.22:55/Images/logo_mail.png' alt='Krishan Murari'></a>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table width='100%' style='border-collapse: collapse; border: 8px solid #ddd; border-bottom: none;
                    color: #666;' align='center' cellpadding='0' cellspacing='0'>
                    <tr>
                        <td align='center'>
                            <table width='100%' border='0' cellpadding='0' cellspacing='0'>
                                <tr>
                                    <td align='left'>
                                        <h2 style='font-size: 20px; color: #014D99; padding: 20px 0 10px 20px; margin: 0'>
                                            Thank You For Your Enquiry</h2>
                                    </td>
                                </tr>
                                <tr>
                                    <td align='center'>
                                        <img src=http://103.241.146.22:55/Images/title_line.png'>
                                    </td>
                                </tr>
                                <tr>
                                    <td style='padding: 20px 20px 10px;' align='left'>
                                        <p style='line-height: 20px; font-size: 13px; padding: 0 0 8px 0; margin: 0;'>
                                           " + name + @"<br />
                                           <p>I would like to thank you for taking time out of your busy schedule to meet with me. I thoroughly enjoyed our conversation and took careful note of your requirements.
I believe very strongly that Krishna Murari can provide you the level of service you expect and deserve so that we can establish a solid relationship with you.</p>
<p>
I welcome the opportunity to be of service to you in any way whatsoever, and look forward to meeting with you again.
Thank you again for your time and consideration. Looking forward to the great opportunities together</p>. <br/>
<br/>

     
                                            
                                        </p>
                                        <div style='font-size: 13px; line-height: 17px;'>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <span>With Best Regards,</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <span>--------------------------------------</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>" + dt.Rows[0]["Name"].ToString() + @"</span></b> <span>| <b>" + dt.Rows[0]["Designation"].ToString() + @"</b>&nbsp;|&nbsp;
                                                    <b>Krishna Murari Infratech Pvt. Ltd.</b></span>
                                            </div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>Phone:</span></b> <span><span>&nbsp;+91-581-2511234, 2510648, " + dt.Rows[0]["mobile"].ToString() + @"&nbsp;</span>
                                                    <span style='font-weight: bold;'></span>&nbsp;<span style='color: rgb(112, 172, 237);'></b>&nbsp; </span></span>
                                            </div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>Email:</span></b><span>" + dt.Rows[0]["USER_NAME"].ToString() + @" | &nbsp;&nbsp;<b>URL: <a href='http://krishnamurari.net/'
                                                    target='_blank'>krishnamurari.net</a></b>&nbsp;&nbsp;&nbsp;</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <b><span>Address:</span></b><span>&nbsp;Teen Paani, Haldwani, Uttarakhand - 263139 | Tel. No. : 05946-246773,</br> Mob:+91-750051111</span></div>
                                            <div style='margin: 0px 0px 0.0001pt; padding: 0px;'>
                                                <span>--------------------------------------</span></div>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td bgcolor='#dddddd' style='padding: 8px 4px 2px;'>
                            <table width='100%' cellpadding='0' cellspacing='0'>
                                <tr>
                                    <td>
                                        <table width='100%' border='0' cellspacing='0' cellpadding='0'>
                                            <tr>
                                                <td width='74%'>
                                                    <p style='padding: 0 0 6px 0; margin: 0; font-size: 11px;'>
                                                        Contact <a rel='nofollow' style='color: #008abc;' href='mailto:care@krishnamurari.net'>
                                                            care@krishnamurari.net</a></p>
                                                    <p style='font-size: 11px; padding-bottom: 6px; margin: 0;'>
                                                        Visit <a rel='nofollow' target='_blank' href='http://krishnamurari.net/' style='color: #008abc;'>
                                                            http://krishnamurari.net/</a></p>
                                                </td>
                                                <td width='26%' align='right' valign='top' style='padding-top: 4px;'>
                                                    <table cellspacing='0' cellpadding='0' style='border-collapse: collapse; border-width: 0;'>
                                                        <tr>
                                                            <td valign='top' style='text-align: right;'>
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/fb.png' alt='Facebook' /></a>&nbsp;
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/tw.png' alt='Twitter' /></a>&nbsp;
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/li.png' alt='LinkedIn' /></a>&nbsp;
                                                                <a rel='nofollow' target='_blank' href='#'>
                                                                    <img hspace='0' border='0' vspace='0' src='http://103.241.146.22:55/Images/go.png' alt='Google Plus' /></a>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                        <p style='color: #333; font-size: 11px; margin: 0 0 5px 0;'>
                                            Teen Paani, Haldwani, Uttarakhand - 263139 | Tel. No. : 05946-246773, Mob:+91-7500511111
                                        </p>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>");


            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("care@krishnamurari.net");
                mail.To.Add(Email);
                mail.Bcc.Add("manoj@inventive.in");
                mail.Subject = "EnquiryToLead";
                mail.Body = sbd.ToString();
                mail.IsBodyHtml = true;
                mail.Priority = MailPriority.High;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "103.241.146.156"; //Host name
                smtp.Port = 25;
                //smtp.Credentials = new System.Net.NetworkCredential
                // ("Postmaster@DEFAULT", "harsh123456");
                smtp.Send(mail);
            }
            catch (Exception)
            {
                throw;
            }
        }

    }


   
}