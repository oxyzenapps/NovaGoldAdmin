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
using System.IO;
using System.Text;
using System.Security.Cryptography;

public partial class login_page : System.Web.UI.Page
{
    SqlDataReader dr;
    //DL Bind = new DL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["login"] != null)
        {

        }
        else { 
        
        
        }
    }

    //Information
    public void MessageBox(string a)
    {
        string b = "<B>Info Messages</B></Br>" + a;
        string str = "csscody.alert('" + b + "');return false;";
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Tooltify", str, true);
    }

    //Error
    public void MessageBoxError(string a)
    {
        string b = "<B>Error Message</B></Br></Br></Br>" + a;
        string str = "csscody.error('" + b + "');return false;";
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Tooltify", str, true);
    }
    public void MessageBox1(string msg)
    {

        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "str", "<script language='javascript'>" + Environment.NewLine + "window.alert('" + msg + "')</script>", false);
    }

    protected void LinkButton4_Click(object sender, EventArgs e)
    {

    }
    //protected void BtnLogin_Click(object sender, EventArgs e)
    //{
    //    SqlConnection conInsert = new SqlConnection(ConfigurationManager.ConnectionStrings["NovaGold"].ToString());
    //    SqlDataAdapter dad = new SqlDataAdapter("spl_CheckLogin '"+txt_username.Text.Trim()+"','"+txt_password.Text.Trim()+"'", conInsert);
    //    DataTable dt = new DataTable();
    //    dad.Fill(dt);
    //    if (dt.Rows[0]["Emp_Id"].ToString() == "0")
    //    {
    //        MessageBox1("User name or password wrong.");
    //    }
    //    else
    //    {
    //        Session["login"] = dt.Rows[0]["Emp_Id"].ToString();
    //        Response.Redirect("AdminSetup/Default2.aspx", false);
    //    }
    //    //accessReminderdata();
    //    dt.Clear();
    //    dad.Dispose();
    //}
    protected void BtnLogin_Click(object sender, EventArgs e)
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["oxyzen_homes"].ToString());


        string password = "";
        password = Encrypt(txt_password.Text.Trim());
        //   SqlConnection conInsert = new SqlConnection(ConfigurationManager.ConnectionStrings["oxyzen_homes"].ToString());
        SqlDataAdapter dad = new SqlDataAdapter("LoginNew '" + txt_username.Text.Trim() + "','" + password + "','" + 3 + "'", con);
        DataTable dt = new DataTable();
        dad.Fill(dt);
        string type = "";
        if (dt.Rows.Count > 0)
        {
            if (dt.Rows[0][0].ToString() == "1")
            {
                MessageBox1("Admin login Successfully.");
                type = "Admin";
            }
            else if (dt.Rows[0][0].ToString() == "2")
            {
                MessageBox1("Developer login Successfully.");
                type = "Both";
            }

            Session["login"] = dt.Rows[0]["applicant_Id"].ToString();
            Session["role_status"] = type;
            Response.Redirect("AdminSetup/Default2.aspx", false);

        }
        else
        {
            MessageBox1("User name or password wrong.");

        }
        //accessReminderdata();
        dt.Clear();
        dad.Dispose();
    }
    private static string Encrypt(string clearText)
    {
        string EncryptionKey = "SOIV2SADEI99212";
        byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
        using (Aes encryptor = Aes.Create())
        {
            Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] {

0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
            encryptor.Key = pdb.GetBytes(32);
            encryptor.IV = pdb.GetBytes(16);
            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms,

encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(clearBytes, 0, clearBytes.Length);
                    cs.Close();
                }
                clearText = Convert.ToBase64String(ms.ToArray());
            }
        }
        return clearText;
    }

}
