using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Services;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
[System.Web.Script.Services.ScriptService]


/// <summary>
/// Summary description for WebService
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class WebService : System.Web.Services.WebService
{

    public WebService()
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]

    public List<string> getname(string prefixText)
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Realstring"].ToString());
        //SqlConnection con = new SqlConnection("data source=111.118.176.155;initial catalog=TB_Client_net_real;uid=TB_Client_net_real;pwd=TB_Client_(*^#^#*@*@^&*46G");
        con.Open();
        SqlCommand cmd = new SqlCommand("Select First_name from tb_client where first_name like @Name+'%'", con);
        cmd.Parameters.AddWithValue("@Name", prefixText);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        List<string> Name = new List<string>();
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            Name.Add(dt.Rows[i][0].ToString());
        }
        return Name;
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public List<string> getname1(string prefixText)
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Realstring"].ToString());
        //SqlConnection con = new SqlConnection("data source=111.118.176.155;initial catalog=TB_Client_net_real;uid=TB_Client_net_real;pwd=TB_Client_(*^#^#*@*@^&*46G");
        con.Open();
        //SqlCommand cmd = new SqlCommand("select  (First_Name+' '+Last_Name) +'-'+Mobile +'-'+(select City_Name from TB_City where City_Id=e.City_Id)[city name]  from TB_Client e where First_Name like @Name+'%'", con);
        SqlCommand cmd = new SqlCommand("select  (First_Name+' '+Last_Name) +'-'+Mobile  from TB_Client where First_Name like @Name+'%'", con);
        cmd.Parameters.AddWithValue("@Name", prefixText);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        List<string> Name1 = new List<string>();
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            Name1.Add(dt.Rows[i][0].ToString());
        }
        return Name1;
    }
}

