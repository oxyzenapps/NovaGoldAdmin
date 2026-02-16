
using System;
using System.Net;
using System.IO;
using System.Data;
using System.Data.SqlClient;

namespace c4Sms
{
    public class SMSAdapter
    {
        public SMSAdapter()
        {
        }


        private const string referalUrl = "http://sms.inventiveinformatics.com/WebServiceSMS.aspx";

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

        public string Send(SMSMessage message)//here we pass a structure variable
        {
            try
            {

                WebClient wc = new WebClient();

                wc.QueryString.Add("User", Username);
                wc.QueryString.Add("passwd", Password);
                wc.QueryString.Add("mobilenumber", message.recipient);
                wc.QueryString.Add("message", message.message);
                wc.QueryString.Add("sid", message.from);               
                wc.QueryString.Add("mtype", message.Type);
                //if (!message.from == string.Empty) wc.QueryString.Add("from", message.from);

                Stream responseStream = wc.OpenRead(referalUrl);
                StreamReader sr = new StreamReader(responseStream);
                string responseString = sr.ReadToEnd();

                // SMSResponse response = new SMSResponse();

                //if (responseString == "Null") response.invalidCredentials = true;

                //if (!response.invalidCredentials) response.success = (decimal.Parse(responseString) > 0);

                //response.response = responseString;

                sr.Close();
                responseStream.Close();
                if (responseString == "True")
                {
                    return "Message Sent";
                }
                else
                {
                    return responseString;
                }
            }
            catch (WebException wx)
            {
                return "Message sending failed!!";
            }
        }
        //public void Send_at_punching(string message,int paid_id)//here we pass a structure variable
        //{
        //    try
        //       {
        //           string mobile = "";
        //           System.Data.SqlClient.SqlDataReader dr;
        //           System.Data.SqlClient.SqlConnection con = new SqlConnection(ConfigurationManager.AppSettings["xxx"]);
        //           System.Data.SqlClient.SqlCommand cmd = new SqlCommand("select Mobile  from account where paid_id=" + paid_id + " ", con);
        //            con.Open();
        //            dr = cmd.ExecuteReader();
        //            if (dr.Read())
        //            {
        //                mobile=dr.GetValue(0).ToString();
        //            }
        //            con.Close();
        //            cmd.Dispose();

        //       System.Net.WebClient wc = new WebClient();

        //        wc.QueryString.Add("user", "KANWHIZZ");
        //        wc.QueryString.Add("pwd", "kanwhizz");
        //        wc.QueryString.Add("from", "Kanwhizz");
        //        wc.QueryString.Add("to", mobile);
        //        wc.QueryString.Add("msg", message);
        //       System.IO. Stream responseStream = wc.OpenRead(referalUrl);
        //       System.IO.StreamReader sr = new StreamReader(responseStream);
        //        string responseString = sr.ReadToEnd();

        //        sr.Close();
        //        responseStream.Close();
               
        //    }
        //    catch (WebException wx)
        //    {
               
        //    }
        //}
    }

    public struct SMSMessage
    {
        
        public string recipient;
        public string message;
        public string Type;
        public string from;// = string.Empty;
       
    }
    
    //public struct SMSResponse
    //{
    //    public bool success;
    //    public bool invalidCredentials;
    //    public string response;
    //}
}
