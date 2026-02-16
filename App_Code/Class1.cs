using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for Class1
/// </summary>
public class Class1
{
	SqlConnection con;
    SqlCommand cmd;
    SqlDataAdapter dap;
    SqlDataReader dr;
    public static string url = "";
    public static string url1 = "";
    public static int l = 0;
    public static int i = 0;
    public static string strij="";
    public Class1()
    {
        con = new SqlConnection(@"Data Source=INVENTIVE5;Initial Catalog=realtyredifined;Integrated Security=true;");
        //con = new SqlConnection("Data Source=180.151.96.172;Initial Catalog=navratnayantra_org_yantra;uid=navratnayantra_org_yantra;pwd=ratna123321");
    }
    
    public void get(string str)
    {
        strij = str;
    }
    public string se()
    {
        return strij;
    }
    public void Open_Close()
    {
        if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }
        else if (con.State == ConnectionState.Open)
        {
            con.Close();
        }
    }
    public int ins_upd_del(string str)
    {
        int i = 0;
        try
        {
            cmd = new SqlCommand(str, con);
            Open_Close();
            i = cmd.ExecuteNonQuery();
        }
        catch { }
        finally
        {
            Open_Close();
        }
        return i;
    }
    public SqlDataReader Select(string str)
    {
        try
        {
            cmd = new SqlCommand(str, con);
            Open_Close();
            dr = cmd.ExecuteReader();
        }
        catch { }
        finally
        {
            Open_Close();
        }
        return dr;
    }
    public int DS_ins_upd_del(string str)
    {
        int i = 0;
        try
        {
            dap = new SqlDataAdapter(str, con);
            DataTable dt = new DataTable();
            dap.Fill(dt);
            i = 1;
        }
        catch { i = 2; }
        return i;
    }
    public DataTable DS_Scanf(string str)
    {
        DataTable dt = null;
        try
        {
            dap = new SqlDataAdapter(str, con);
            dt = new DataTable();
            dap.Fill(dt);
        }
        catch { }
        return dt;
    }
    

}
