using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Web.Services;
using System.Drawing;
using System.Text;


public partial class Default2 : System.Web.UI.Page
{

    //SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Realstring"].ToString());
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["NovaGold"].ToString());
    SqlConnection con_oxy = new SqlConnection(ConfigurationManager.ConnectionStrings["oxyzen_homes"].ToString());
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["login"] != null)
        {
            if (HiddenField1.Value == "1")
            {
                MessageBoxError("Internet connection is down!");
            }

            if (Request.QueryString["action"] != null)
            {
                Response.Clear();
                Session.Abandon();
                Response.End();
                BindEnquiry();
            }


            if (!IsPostBack)
            {

                BindEnquiry();

                ShowOuter();

            }
        }
            else
            {
                this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), Guid.NewGuid().ToString("N"), "self.parent.location='../login.aspx';", true);
            }
        


    }



    //fun to show message box
    public void MessageBoxError(string str)
    {
        System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "jAlert('" + str + "');", true);

    }

    //fun to check Internet connection
    public void CheckConn()
    {
        System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript1", "checkconnection();", true);
    }

    //fun to show outer gridview
    public void ShowOuter()
    {
        DataTable dt = new DataTable();
        dt = ShowLink(Session["login"].ToString());
        StringBuilder sb=new StringBuilder();

        sb.Append(@"  <div id='accordion1' class='accordion no-margin'>");

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            
            SqlDataAdapter da = new SqlDataAdapter("sp_ShowInnerLink '" + dt.Rows[i]["Pageid"].ToString() + "','" + Session["login"].ToString() + "','Admin','1'", con);
            DataTable dtl = new DataTable();
          
            
            da.Fill(dtl);

            sb.Append(@"
<div class='accordion-group'>
              <div class='accordion-heading'>
     
                <a href='#" + i.ToString() + @"' data-parent='#accordion1' data-toggle='collapse' class='accordion-toggle'>
                  " + dt.Rows[i]["Page_name"].ToString() + @" 
                </a>
              </div>
              <div class='accordion-body collapse' id='" + i.ToString() + @"' style='height: 0px;'>
                <div class='accordion-inner'>
                    <div class='viewport'>
                      <div class='overview' id='url' style='top: 0px;'>
                         <ul class='contents'> ");
            for (int s = 0; s < dtl.Rows.Count; s++)
            {
               
                sb.Append(@"     <li>
                      <a href='" + dtl.Rows[s]["Pageurl"].ToString() + @"' target='someFrame'  class='pageurl' page_url=" + dtl.Rows[s]["Pageurl"].ToString() + @"><img src='" + dtl.Rows[s]["Imageurl"].ToString() + @"'  alt='Avatar'/> " + dtl.Rows[s]["Page_name"].ToString() + @"</a>
                    </li> ");
               
                
                
            }

            sb.Append(@"     </ul>
                      </div>
                    </div>
                  </div>
                </div>
            </div> ");

        }
        sb.Append("  </div> ");
        Label1.Text = sb.ToString();

    }
    protected void gvwInner_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        e.Row.Attributes["style"] = "cursor:pointer";
    }
    [WebMethod]

    public DataTable ShowLink(string userid)
    {
        //SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Realstring"].ToString());
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["NovaGold"].ToString());
        SqlDataAdapter dad = new SqlDataAdapter("exec sp_ShowLinkEmp '" + userid + "','Admin'", con);
        //dad.SelectCommand.CommandType = CommandType.StoredProcedure;
        DataTable dt = new DataTable();
        //dad.SelectCommand.Parameters.AddWithValue("@userid", userid);
        dad.Fill(dt);
        dad.Dispose();
        return dt;
    }
    [WebMethod]

    public DataTable ShowInnerLink(int ParentId, string userid)
    {
        //SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Realstring"].ToString());
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["NovaGold"].ToString());


        SqlDataAdapter dad = new SqlDataAdapter("sp_ShowInnerLink", con);
        dad.SelectCommand.CommandType = CommandType.StoredProcedure;
        DataTable dt = new DataTable();
        dad.SelectCommand.Parameters.AddWithValue("@ParentId", ParentId);
        dad.SelectCommand.Parameters.AddWithValue("@userid", "prateeksha@inventive.in");
        dad.SelectCommand.Parameters.AddWithValue("@role_status", "Admin");
        dad.SelectCommand.Parameters.AddWithValue("@desi_id", "1");
        dad.Fill(dt);
        dad.Dispose();
        return dt;
    }
    [WebMethod]

    public static string  pageurl_id( string pageurl)
    {

        //SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["Realstring"].ToString());
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["NovaGold"].ToString());
        SqlDataAdapter sda = new SqlDataAdapter(@"select * from tb_pagemaster where Pageurl='"+pageurl+"' and type='active' and ParentId is not null", con);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        for (int i = 0; i < dt.Rows.Count; i++)
			{
                HttpContext.Current.Session["pageurl"] = dt.Rows[i]["pageurl"].ToString();
            
			}
      
        return "success";
    }

    //protected void BindEnquiry()
    //{
    //    string loginCode = Session["login"].ToString();
    //    if (con.State == ConnectionState.Closed)
    //    {
    //        con.Open();
    //    }
    //    string str = "easyloandeal_com.dbo.BindEmpName '" + loginCode + "'";
    //    SqlCommand com = new SqlCommand(str, con);
    //    SqlDataReader reader = com.ExecuteReader();
    //    reader.Read();
    //    lblWelcome.Text = reader["Name"].ToString();
    //    lblemail.Text = reader["email"].ToString();
    //    lblmobile.Text = reader["Mobile"].ToString();
    //    ImageUser.ImageUrl = reader["UserImage"].ToString();
    //    Imageuser1.ImageUrl = reader["UserImage"].ToString();
    //    if (con.State == ConnectionState.Open)
    //    {
    //        con.Close();
    //    }
    //}
    protected void BindEnquiry()
    {
        string loginCode = Session["login"].ToString();
        if (con_oxy.State == ConnectionState.Closed)
        {
            con_oxy.Open();
        }
        //string str = "BindEmpName '" + loginCode + "'";
        string str = "BindEmpNameNew '" + loginCode + "'";
        SqlCommand com = new SqlCommand(str, con_oxy);
        SqlDataReader reader = com.ExecuteReader();
        reader.Read();
        lblWelcome.Text = reader["Name"].ToString();
        lblemail.Text = reader["email"].ToString();
        lblmobile.Text = reader["Mobile_No"].ToString();
        ImageUser.ImageUrl = reader["UserImage"].ToString();
        Imageuser1.ImageUrl = reader["UserImage"].ToString();
        if (con_oxy.State == ConnectionState.Open)
        {
            con_oxy.Close();
        }
    }

}
