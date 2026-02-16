using System;
using System.Collections.Generic;
using System.Web;
using System.Text;
using System.Data;
using System.Net.Mail;

/// <summary>
/// Summary description for CRM_MAIL
/// </summary>
public class CRM_MAIL
{
    public void mailtocrm(string userid)
	{
        StringBuilder sb = new StringBuilder();

        sb.Append(@"PLEASE CHECK THE MAIL");
        try
        {
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress("thanendrakumar@gmail.com");
            mail.To.Add(userid);
            mail.Subject = "Your order Have Been Placed";
            mail.Body = sb.ToString();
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
