using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml;
using DataTier;



/// <summary>
/// Summary description for BusinessLogic
/// </summary>
public class BusinessLogic
{

    public BusinessLogic()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public static string GetRandomclientCode(int no)
    {
        string str = "";
        SqlDataReader dr;
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Realstring"].ToString());
        SqlCommand cmd = new SqlCommand("if not exists (select Client_Code from TB_Client where Client_Code in (select (round(rand()*(" + no + "),(0)))))begin select (round(rand()*(" + no + "),(0)))end ", con);
        con.Open();
        dr = cmd.ExecuteReader();
        if (dr.Read())
        {
            str = dr.GetValue(0).ToString();
        }
        con.Close();
        cmd.Dispose();
        return str;
    }
    public static string GetRandomBrokerid(int number)
    {
        string str = "";
        SqlDataReader dr;
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Realstring"].ToString());
        SqlCommand cmd = new SqlCommand("if not exists (select Broker_Id from TB_Broker where Broker_Id in (select (round(rand()*(999999),(0)))))begin select (round(rand()*(999999),(0)))end ", con);
        con.Open();
        dr = cmd.ExecuteReader();
        if (dr.Read())
        {
            str = dr.GetValue(0).ToString();
        }
        con.Close();
        cmd.Dispose();
        return str;
    }
    public static string GetRandomEmployeeid(int number)
     {
        string str = "";
        SqlDataReader dr;
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Realstring"].ToString());
        SqlCommand cmd = new SqlCommand("if not exists (select User_Id from TB_Employee where User_Id in (select (round(rand()*(" + number + "),(0)))))begin select (round(rand()*(" + number + "),(0)))end ", con);
        con.Open();
        dr = cmd.ExecuteReader();
        if (dr.Read())
        {
            str = dr.GetValue(0).ToString();
        }
        con.Close();
        cmd.Dispose();
        return str;
    }





}
