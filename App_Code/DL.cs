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
using System.Configuration;
/// <summary>
/// Summary description for DL
/// </summary>
public class DL
{
    SqlConnection con = null;
    public SqlConnection connection()
    {
        string str = "";
        con = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["Realstring"].ToString());

        if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }
        return con;
    }
}

