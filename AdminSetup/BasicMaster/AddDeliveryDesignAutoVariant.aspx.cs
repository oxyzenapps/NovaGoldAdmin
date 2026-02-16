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
using System.Drawing;
using System.Web.Services;
using System.Collections.Generic;

public partial class AdminSetup_Setting_contact_type : System.Web.UI.Page
{
    //SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["oxyzen_homes"].ToString());
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["NovaGold"].ToString());

    protected void Page_Load(object sender, EventArgs e)
    {
        HtmlLink linkcss = new HtmlLink();
        //linkcss.Attributes.Add("href", "css/Table.css");
        linkcss.Attributes.Add("type", "text/css");
        linkcss.Attributes.Add("rel", "Stylesheet");
        Page.Header.Controls.Add(linkcss);


        if (Session["login"] != null)
        {
            if (!IsPostBack)
            {


                bindDeliveryDesign();


            }
        }
        else
        {
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), Guid.NewGuid().ToString("N"), "self.parent.location='../../login.aspx';", true);
        }
    }



    protected void Page_LoadComplete(object sender, EventArgs e)
    {

    }








    public void addnewcontact()
    {
        try
        {
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            string count = "0";

            if (Variant1ID.Text.Split('~').Length == Variant2ID.Text.Split('~').Length && Variant2ID.Text.Split('~').Length == Variant3ID.Text.Split('~').Length && Variant1ID.Text!="" && Variant2ID.Text != "" && Variant3ID.Text != "")
            {
                count = "3";
            }
            else if (Variant1ID.Text.Split('~').Length == Variant2ID.Text.Split('~').Length)
            {
                count = "2";

            }
            else if (Variant1ID.Text.Split('~').Length != 0)
            {
                count = "1";

            }

            //string[] str1 = ddlItemVariantID1.SelectedValue.Split('~');
            //string[] str2 = ddlItemVariantID2.SelectedValue.Split('~');

            //string[] str3 = ddlItemVariantID3.SelectedValue.Split('~');
            //string[] list;
            //List<string> termsList = new List<string>();
            //List<string> termsList1 = new List<string>();
            //List<string> termsList2 = new List<string>();
            //List<string> termsList4 = new List<string>();

            //termsList.Add(str1[0].ToString());
            //termsList.Add(str1[1].ToString());

            //termsList1.Add(str2[0].ToString());
            //termsList1.Add(str2[1].ToString());

            //termsList2.Add(str3[0].ToString());
            //termsList2.Add(str3[1].ToString());

            //termsList.Add(str4.ToString());
            //termsList1.Add(str5.ToString());
            ////termsList2.Add(str6.ToString());

            //string tagValueList = Variant1ID.Text;
            //string[] TagValue = tagValueList.Split('~');
            //foreach (string TagValueID in TagValue )

            //int result1 = str4.GetLength(0);
            {


                int x = 0;
                SqlCommand cmd = null;
                string[] str4 = Variant1ID.Text.Split('~');
                string[] str5 = Variant2ID.Text.Split('~');
                //string[] str6 = Variant3ID.Text.Split('~');
                string[] str3 = ddlItemVariantID3.SelectedValue.Split('~');




                if (str4.Length != str5.Length)
                {
                    MessageBox("Plese Select equal Items in Item Variant 1 and 	Item Variant 2.....");
                }
                else
                {

                        for (int i = 0; i < str4.Length; i++)
                        {
                            cmd = new SqlCommand("exec Insert_DeliveryDesignVariant  @ItemVariantCount =" + count + ", @DeliveryDesignID='" + ddlDeliveryDesign.SelectedValue + "',@LineID1=1 ,@ItemVariantID1='" + str4[i] + "' ,@LineID2=2,@ItemVariantID2='" + str5[i] + "',@LineID3=3,@ItemVariantID3='" + str3[0] + "'", con);
                            x = cmd.ExecuteNonQuery();
                        }


                        if (x > 0)
                        {
                            MessageBox("Insert successfully");
                        }
                        else
                        {
                            MessageBox(" Data Not Insert.....");
                        }

                        cmd.Dispose();
                    }




                    if (con.State == ConnectionState.Open)
                    {

                        con.Close();
                    }
                }

            
        }

        catch (Exception ex)
        {




            MessageBox("Some Network Problem .....");




        }
    }




//        {

//            SqlCommand cmd = new SqlCommand("exec Insert_DeliveryDesignVariant  @ItemVariantCount =" + count + ", @DeliveryDesignID='" + ddlDeliveryDesign.SelectedValue + "',@LineID1=" + str4[1] + " ,@ItemVariantID1='" + str4[0] + "' ,@LineID2=" + str5[2] + ",@ItemVariantID2='" + str5[1] + "',@LineID3=" + str3[1] + ",@ItemVariantID3='" + str3[0] + "'", con);
//            SqlCommand cmd1 = new SqlCommand("exec Insert_DeliveryDesignVariant  @ItemVariantCount =" + count + ", @DeliveryDesignID='" + ddlDeliveryDesign.SelectedValue + "',@LineID1=" + str4[3] + " ,@ItemVariantID1='" + str4[2] + "' ,@LineID2=" + str5[4] + ",@ItemVariantID2='" + str5[3] + "',@LineID3=" + str3[0] + ",@ItemVariantID3='" + str3[0] + "'", con);
//            int x = cmd.ExecuteNonQuery();
//           int xy = cmd1.ExecuteNonQuery();

//            if (x > 0 && xy > 0) 
//            {
//                MessageBox("Insert successfully");

//            }
//            else
//            {
//                MessageBox(" Data Not Insert.....");
//            }



//            cmd.Dispose();
//          cmd1.Dispose();


//            // bindgrid();
//            if (con.State == ConnectionState.Open)
//            {

//                con.Close();
//            }
//        }
//    }
//    catch (Exception ex)
//    {

//        MessageBox("Some Network Problem .....");


//    }
//}


//string[] str1 = ddlItemVariantID1.SelectedValue.Split('~');
//string[] str2 = ddlItemVariantID2.SelectedValue.Split('~');

//string[] str3 = ddlItemVariantID3.SelectedValue.Split('~');
//string[] list;
//List<string> termsList = new List<string>();
//List<string> termsList1 = new List<string>();
//List<string> termsList2 = new List<string>();
//List<string> termsList4 = new List<string>();

//termsList.Add(str1[0].ToString());
//termsList.Add(str1[1].ToString());

//termsList1.Add(str2[0].ToString());
//termsList1.Add(str2[1].ToString());

//termsList2.Add(str3[0].ToString());
//termsList2.Add(str3[1].ToString());

//termsList.Add(str4.ToString());
//termsList1.Add(str5.ToString());
//termsList2.Add(str6.ToString());

//    SqlCommand cmd = null;
//    if (termsList.Count > 0) {
//        string count1 = termsList.Count.ToString();
//    cmd = new SqlCommand("exec Insert_DeliveryDesignVariant  @ItemVariantCount =" + count1 + ", @DeliveryDesignID='" + ddlDeliveryDesign.SelectedValue + "',@LineID1=" + str1[1] + " ,@ItemVariantID1='" + ItemVariantID1s + "' ,@LineID2=" + str2[1] + ",@ItemVariantID2='" + ItemVariantID2s + "',@LineID3=" + str3[1] + ",@ItemVariantID3='" + str3[0] + "'", con);
//    int x = cmd.ExecuteNonQuery();
//}
//    if (termsList1.Count > 0)
//    {
//        cmd = new SqlCommand("exec Insert_DeliveryDesignVariant  @ItemVariantCount =" + count + ", @DeliveryDesignID='" + ddlDeliveryDesign.SelectedValue + "',@LineID1=" + str1[1] + " ,@ItemVariantID1='" + ItemVariantID1s + "' ,@LineID2=" + str2[1] + ",@ItemVariantID2='" + ItemVariantID2s + "',@LineID3=" + str3[1] + ",@ItemVariantID3='" + str3[0] + "'", con);
//int x = cmd.ExecuteNonQuery();
//    }
//    if (termsList2.Count > 0)
//    {
//        cmd = new SqlCommand("exec Insert_DeliveryDesignVariant  @ItemVariantCount =" + count + ", @DeliveryDesignID='" + ddlDeliveryDesign.SelectedValue + "',@LineID1=" + str1[1] + " ,@ItemVariantID1='" + ItemVariantID1s + "' ,@LineID2=" + str2[1] + ",@ItemVariantID2='" + ItemVariantID2s + "',@LineID3=" + str3[1] + ",@ItemVariantID3='" + str3[0] + "'", con);
//int x = cmd.ExecuteNonQuery();
//    }
//    string ListVariant1 = Variant1ID.Text;
//string[] str = ListVariant1.Split(',');

//    foreach (string ItemVariantID1s in str1)
//    {
//        {

//            cmd = new SqlCommand("exec Insert_DeliveryDesignVariant  @ItemVariantCount =" + count + ", @DeliveryDesignID='" + ddlDeliveryDesign.SelectedValue + "',@LineID1=" + str1[1] + " ,@ItemVariantID1='" + ItemVariantID1s + "' ,@LineID2=" + str2[1] + ",@ItemVariantID2='" + ItemVariantID2s + "',@LineID3=" + str3[1] + ",@ItemVariantID3='" + str3[0] + "'", con);
//int x = cmd.ExecuteNonQuery();
//            if (x > 0)
//            {
//                MessageBox("Insert successfully");

//            }
//            else
//            {
//                MessageBox(" Data Not Insert.....");
//            }


//        }
//    }
// cmd.Dispose();


// bindgrid();
//        if (con.State == ConnectionState.Open)
//        {

//            con.Close();
//        }
//    }
//    catch (Exception ex)
//    {

//        MessageBox("Some Network Problem .....");

//    }
//}
public void MessageBox(string msg)
    {
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "str", "<script language='javascript'>" + Environment.NewLine + "window.alert('" + msg + "')</script>", false);
    }
    protected void btn_save_Click(object sender, EventArgs e)
    {
        try
        {
            if (ViewState["id"] == null)
            {
                addnewcontact();
                clear();
            }

        }
        catch
        {
        }
    }



    public void clear()
    {
        ddlDeliveryDesign.ClearSelection();
        ddlItemVariantID1.ClearSelection();
        ddlItemVariantID2.ClearSelection();
        ddlItemVariantID3.ClearSelection();
        Variant1.Text = "";
        Variant1ID.Text = "";
        Variant2.Text = "";
        Variant2ID.Text = "";
        Variant3.Text = "";
        Variant3ID.Text = "";
        LineID1.Text = "";
        LineID2.Text = "";
        LineID3.Text = "";

    }

    protected void btn_edit_cnl_Click(object sender, EventArgs e)
    {
        //clear();
        Response.Redirect(Page.Request.RawUrl);

    }
    protected void btnback_Click(object sender, EventArgs e)
    {
        Response.Redirect("DeliveryDesignVariants.aspx");
    }

    protected void ddlDeliveryDesign_SelectedIndexChanged(object sender, EventArgs e)

    {


        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.get_DeliveryDesign_Variant_OptionList '" + ddlDeliveryDesign.SelectedValue + "',@LineID=1", con);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        dt.Columns.Add("Combined", typeof(string), "ItemVariantID+'~'+LineID");
        if (dt.Rows.Count > 0)
        {

            ddlItemVariantID1.DataSource = dt;
            ddlItemVariantID1.DataTextField = "ItemVariantDescription";
            ddlItemVariantID1.DataValueField = "Combined";
            ddlItemVariantID1.DataBind();

        }
        else
        {
            ddlItemVariantID1.Items.Clear();

        }


        SqlDataAdapter sda1 = new SqlDataAdapter(@"exec NovaGold.dbo.get_DeliveryDesign_Variant_OptionList '" + ddlDeliveryDesign.SelectedValue + "',@LineID=2", con);
        DataTable dt1 = new DataTable();
        sda1.Fill(dt1);

        dt1.Columns.Add("Combined", typeof(string), "ItemVariantID+'~'+LineID");
        if (dt1.Rows.Count > 0)
        {
            ddlItemVariantID2.DataSource = dt1;
            ddlItemVariantID2.DataTextField = "ItemVariantDescription";
            ddlItemVariantID2.DataValueField = "Combined";
            ddlItemVariantID2.DataBind();

        }
        else
        {
            ddlItemVariantID2.Items.Clear();

        }
        SqlDataAdapter sda2 = new SqlDataAdapter(@"exec NovaGold.dbo.get_DeliveryDesign_Variant_OptionList '" + ddlDeliveryDesign.SelectedValue + "',@LineID=3", con);
        DataTable dt2 = new DataTable();
        sda2.Fill(dt2);
        dt2.Columns.Add("Combined", typeof(string), "ItemVariantID+'~'+LineID");
        if (dt2.Rows.Count > 0)
        {
            ddlItemVariantID3.DataSource = dt2;
            ddlItemVariantID3.DataTextField = "ItemVariantDescription";
            ddlItemVariantID3.DataValueField = "Combined";
            ddlItemVariantID3.DataBind();

        }
        else
        {
            ddlItemVariantID3.Items.Clear();
  
        }

        Variant1.Text = "";
        Variant1ID.Text = "";
        Variant2.Text = "";
        Variant2ID.Text = "";
        Variant3.Text = "";
        Variant3ID.Text = "";
        LineID1.Text = "";
        LineID2.Text = "";
        LineID3.Text = "";
    }

    public void bindDeliveryDesign()
    {
        SqlDataAdapter adp = new SqlDataAdapter(" exec dbo.[BindItemDeliverydesign]", con);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlDeliveryDesign.DataSource = dt;
            ddlDeliveryDesign.DataTextField = "DeliveryDesignDescription";
            ddlDeliveryDesign.DataValueField = "DeliveryDesignID";
            ddlDeliveryDesign.SelectedValue = null;
            ddlDeliveryDesign.DataBind();
        }

    }

    protected void ddlItemVariantID1_SelectedIndexChanged(object sender, EventArgs e)
    {
        string[] str1 = ddlItemVariantID1.SelectedValue.Split('~');
        if (Variant1.Text == "")
        {
            Variant1.Text = ddlItemVariantID1.SelectedItem.ToString();
            Variant1ID.Text = str1[0];
            LineID1.Text = str1[1];
        }
        else
        {
            Variant1.Text = Variant1.Text + "~" + ddlItemVariantID1.SelectedItem.ToString();
            Variant1ID.Text = Variant1ID.Text + "~" + str1[0];
            LineID1.Text = LineID1.Text + "~" + str1[1];
        }
        ddlItemVariantID1.ClearSelection();
    }

    protected void ddlItemVariantID2_SelectedIndexChanged(object sender, EventArgs e)
    {
        string[] str2 = ddlItemVariantID2.SelectedValue.Split('~');
        if (Variant2.Text == "")
        {
            Variant2.Text = ddlItemVariantID2.SelectedItem.ToString();
            Variant2ID.Text = str2[0];
            LineID2.Text = str2[1];
        }
        else
        {
            Variant2.Text = Variant2.Text + "~" + ddlItemVariantID2.SelectedItem.ToString();
            Variant2ID.Text = Variant2ID.Text + "~" + str2[0];
            LineID2.Text = LineID2.Text + "~" + str2[1];
        }
        ddlItemVariantID2.ClearSelection();
    }

    protected void ddlItemVariantID3_SelectedIndexChanged(object sender, EventArgs e)
    {
        string[] str3 = ddlItemVariantID3.SelectedValue.Split('~');
        if (Variant3.Text == "")
        {
            Variant3.Text = ddlItemVariantID3.SelectedItem.ToString();
            Variant3ID.Text = str3[0];
            LineID3.Text = str3[1];

        }
        else
        {
            Variant3.Text = Variant3.Text + "~" + ddlItemVariantID3.SelectedItem.ToString();
            Variant3ID.Text = Variant3ID.Text + "~" + str3[0];
            LineID3.Text = LineID3.Text + "~" + str3[1];
        }
        ddlItemVariantID3.ClearSelection();
    }
}


