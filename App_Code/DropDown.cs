using System;
using System.Collections.Generic;
using System.Web;

using System.Data.SqlClient;
using System.Data;
using System.Configuration;


/// <summary>
/// Summary description for DropDown
/// </summary>
public class DropDown
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Realstring"].ToString());
	public DropDown()
	{	 

	}

    public DataTable BindDropDownTime()
    {
        SqlDataAdapter da = new SqlDataAdapter("exec BindTimeDropDown", con);
        DataTable dt = new DataTable();
        da.Fill(dt);
        return dt;

    }

}