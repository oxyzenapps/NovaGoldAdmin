using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.IO;
using System.Net;

/// <summary>
/// Summary description for smslabella
/// </summary>

namespace L4sms
{
    public class smslabella
    {
        public smslabella()
        {

        }
        private const string referalUrl = "http://sms.sms-india.net/WebServiceSMS.aspx";
        //private const string referalUrl = "http://sms.sms-india.net/WebServiceSMS.aspx";
        private const string smsCountUrl = "http://transms.inventiveinformatics.com/Webservicesms_get_userbalance.aspx";
        private string username;
        public string Username
        {
            get { return username; }
            set { username = value; }

        }

        private string password;
        public string Password
        {
            get { return password; }
            set { password = value; }
        }

        

        public string Send(SMSmessage message)
        {
            try
            {
                WebClient wc = new WebClient();
                wc.QueryString.Add("User", "religare");

                wc.QueryString.Add("passwd", "63307482");

                wc.QueryString.Add("mobilenumber", message.recipient);

                wc.QueryString.Add("message", message.message);

                wc.QueryString.Add("sid", "religare");

                wc.QueryString.Add("mtype", "N");

                Stream responseStream = wc.OpenRead(referalUrl);

                StreamReader sr = new StreamReader(responseStream);
                string responseString = sr.ReadToEnd();

                sr.Close();
                responseStream.Close();
                if (responseString == "Messages Sent Successfully")
                {
                    return "Message Send";
                }
                else
                {

                    return responseString;
                }
            }
            catch
            {

                return "Message Sending Fail";
            }


        }
        public string Read()
        {
            try
            {
                WebClient wc = new WebClient();
                wc.QueryString.Add("User", "SHUBH NIVESHindia");
                wc.QueryString.Add("passwd", "SHUBH NIVESH@123");
                Stream responseStream1 = wc.OpenRead(smsCountUrl);
                StreamReader sr1 = new StreamReader(responseStream1);
                string responseString1 = sr1.ReadToEnd();
                sr1.Close();
                responseStream1.Close();
                return responseString1;
            }
            catch
            {

                return "Not Found";
            }


        }
    }

    public struct SMSmessage
    {
        public string recipient;
        public string message;
        public string Type;
        public string from;

    }
}
