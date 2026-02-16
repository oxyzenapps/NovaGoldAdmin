<%@ WebHandler Language="C#" Class="Booking_NO" %>

using System;
using System.Web;
using System.Data.SqlClient;
using System.Configuration;
using System.Text;

public class Booking_NO : IHttpHandler
{

    public void ProcessRequest(HttpContext context)
    {
        string prefixText = context.Request.QueryString["q"];
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["ode_database"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                //cmd.CommandText = "Select (full_name+' : '+applicant_id) as full_name from ode.dbo.contact_information where mobile like '" + prefixText + "%' ";
                //cmd.CommandText = "Select (ci.full_name+' : '+ci.applicant_id) as full_name from ode.dbo.Contact_information ci left join ode.dbo.user_email e on ci.applicant_Id=e.applicant_Id left join ode.dbo.user_mobile m on e.applicant_id=m.applicant_id where (ci.mobile like '" + prefixText + "%' or ci.full_name like '%" + prefixText + "%' or ci.email like '%" + prefixText + "%') and  (e.isverified<>'Y' or m.isverified<>'Y' )";
                cmd.CommandText = "Select (ci.full_name+' : '+ci.mobile+' : '+ci.email+' : '+ci.applicant_id) as full_name from ode.dbo.Contact_information ci left join ode.dbo.user_email e on ci.applicant_Id=e.applicant_Id left join ode.dbo.user_mobile m on e.applicant_id=m.applicant_id where (ci.mobile like '" + prefixText + "%' or ci.full_name like '%" + prefixText + "%' or ci.email like '%" + prefixText + "%')";
                cmd.Connection = conn;
                StringBuilder sb = new StringBuilder();
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        sb.Append(sdr["full_name"]).Append(Environment.NewLine);
                    }
                }
                conn.Close();
                context.Response.Write(sb.ToString());
            }
        }
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}