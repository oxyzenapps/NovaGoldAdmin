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
using System.IO;
public partial class AdminSetup_Setting_contact_type : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ode_database"].ToString());
    //SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["oxyzen_homes"].ToString());
    SqlConnection con_NovaGold = new SqlConnection(ConfigurationManager.ConnectionStrings["NovaGold"].ToString());
    protected void Page_Load(object sender, EventArgs e)
    {
        HtmlLink linkcss = new HtmlLink();
        //linkcss.Attributes.Add("href", "css/Table.css");
        linkcss.Attributes.Add("type", "text/css");
        linkcss.Attributes.Add("rel", "Stylesheet");
        Page.Header.Controls.Add(linkcss);
        header1.addnew += new EventHandler(header1_addnew);
        header1.editrecord += new EventHandler(header1_editrecord);
        header1.deleterecord += new EventHandler(header1_deleterecord);
        header1.reloadframe += new EventHandler(header1_reloadframe);

        if (Session["login"] != null)
        {
            if (!IsPostBack)
            {

                bindgrid();
                bindUnitID();
                BindHarmonicCode();
            //    BindCountryCode();
               // BindGSTRateShortCode();
            }
        }
        else
        {
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), Guid.NewGuid().ToString("N"), "self.parent.location='../../login.aspx';", true);
        }
    }
    public void BindHarmonicCode()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.bind_GSTHarmonicCode", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlharmoniccode.DataSource = dt;
            ddlharmoniccode.DataTextField = "HarmonicCode";
            ddlharmoniccode.DataValueField = "HarmonicCodeID";
            ddlharmoniccode.DataBind();

        }
        else
        {
            ddlharmoniccode.DataSource = null;
            ddlharmoniccode.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }
    //public void BindCountryCode()
    //{
    //    SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.bind_CountryCode", con_NovaGold);
    //    DataTable dt = new DataTable();
    //    sda.Fill(dt);
    //    if (dt.Rows.Count > 0)
    //    {
    //        ddlcountrycode.DataSource = dt;
    //        ddlcountrycode.DataTextField = "idd_prefix";
    //        ddlcountrycode.DataValueField = "country_id";
    //        ddlcountrycode.DataBind();

    //    }
    //    else
    //    {
    //        ddlcountrycode.DataSource = null;
    //        ddlcountrycode.DataBind();
    //    }
    //    dt.Clear();
    //    sda.Dispose();
    //}
    //public void BindGSTRateShortCode()
    //{
    //    SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.bind_GstRateShortCode", con_NovaGold);
    //    DataTable dt = new DataTable();
    //    sda.Fill(dt);
    //    if (dt.Rows.Count > 0)
    //    {
    //        ddlgstcode.DataSource = dt;
    //        ddlgstcode.DataTextField = "GSTRateShortCode";
    //        ddlgstcode.DataValueField = "ComponentRatesID";
    //        ddlgstcode.DataBind();

    //    }
    //    else
    //    {
    //        ddlgstcode.DataSource = null;
    //        ddlgstcode.DataBind();
    //    }
    //    dt.Clear();
    //    sda.Dispose();
    //}

    public void bindUnitID()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.bind_Unit_id1", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlunitid.DataSource = dt;
            ddlunitid.DataTextField = "Unit_name";
            ddlunitid.DataValueField = "Unit_id1";
            ddlunitid.DataBind();

        }
        else
        {
            ddlunitid.DataSource = null;
            ddlunitid.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }


    public void searchjs()
    {
        System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "s1h9l", "$(document).ready(function () { $('#gvwRecord tbody').before('<thead><tr></tr></thead><tfoot><tr></tr></tfoot>'); $('#gvwRecord thead tr,#gvwRecord tfoot tr').append($('#gvwRecord th')); $('#gvwRecord tbody tr:first').remove(); $('#gvwRecord tfoot th').each(function () { var title = $(this).text(); $(this).html('<input type=text placeholder=Search ' + title + ' />'); }); var table = $('#gvwRecord').DataTable({stateSave: false}); table.columns().every(function () { var that = this; $('input', this.footer()).on('keyup change', function () { if (that.search() !== this.value) { that .search(this.value) .draw(); } }); }); });", true);
    }

    protected void Page_LoadComplete(object sender, EventArgs e)
    {
        searchjs();
    }
    void header1_addnew(object sender, EventArgs e)
    {
        ImageItemClass.Visible =false;
        clear();
        ViewState["id"] = null;
        //HiddenField1.Value = null;
        UpdatePanel2.Update();
        btn_save.Text = "Save";
        bindgrid();
        System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock('Item Class master', 'Button2');", true);

    }

    void header1_reloadframe(object sender, EventArgs e)
    {

        Response.Redirect(Page.Request.RawUrl);
    }


    void header1_editrecord(object sender, EventArgs e)
    {
       ImageItemClass.Visible = true;
        int count = 0;
        for (int i = 0; i < gvwRecord.Rows.Count; i++)
        {
            CheckBox chkmarks = (CheckBox)(gvwRecord.Rows[i].FindControl("cbselectrow"));

            Label lbl_srno = (Label)(gvwRecord.Rows[i].FindControl("lbl_srno"));
            Label lblitemclassdescription = (Label)(gvwRecord.Rows[i].FindControl("lblitemclassdescription"));
          Label lblitemclassunit = (Label)(gvwRecord.Rows[i].FindControl("lblitemclassunit"));
           // Label lblharmoniccode = (Label)(gvwRecord.Rows[i].FindControl("lblharmoniccode"));
          //  Label lblcountrycode = (Label)(gvwRecord.Rows[i].FindControl("lblcountrycode"));
          //  Label lblgstrateshortcode = (Label)(gvwRecord.Rows[i].FindControl("lblgstrateshortcode"));
          //  Label lblitemclassimage = (Label)(gvwRecord.Rows[i].FindControl("lmgitemclassimage"));
            if (chkmarks.Checked)
            {
                count = count + 1;
                HiddenField1.Value = lbl_srno.Text;
            }

        }
        if (count == 1)
        {
            btn_save.Text = "Update";
            GetRecord(HiddenField1.Value);
            System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock('Item Class Master', 'Button2');", true);
        }
        else if (count == 0)
        {
            MessageBox("Please select a row.");
        }
        else
        {
            MessageBox("Please select only one row.");
        }

    }

    public void GetRecord(string lbl_srno)
    {
        SqlDataAdapter adp = new SqlDataAdapter(" exec NovaGold.dbo.GetItemClassMaster'" + lbl_srno.ToString() + "'",con_NovaGold);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {


            txtitemclassdescription.Text = dt.Rows[0]["ItemClassDescription"].ToString();
           ddlunitid.SelectedValue = dt.Rows[0]["ItemClassUnit"].ToString();
           ImageItemClass.ImageUrl = dt.Rows[0]["ItemClassImage"].ToString();
         ddlharmoniccode.SelectedValue = dt.Rows[0]["HarmonicCode"].ToString();
      // ddlcountrycode.SelectedValue = dt.Rows[0]["CountryCode"].ToString();
       //  ddlgstcode.SelectedValue = dt.Rows[0]["GSTRateShortCode"].ToString();
            // ImageItemClass.Visible = true;

            ViewState["id"] = lbl_srno.ToString();
        }
        UpdatePanel2.Update();
    }

    void header1_deleterecord(object sender, EventArgs e)
    {

        int count = 0;
        for (int i = 0; i < gvwRecord.Rows.Count; i++)
        {
            CheckBox chkmarks = (CheckBox)(gvwRecord.Rows[i].FindControl("cbselectrow"));
            Label lbl_srno = (Label)gvwRecord.Rows[i].FindControl("lbl_srno");
            if (chkmarks.Checked)
            {
                count = count + 1;
                HiddenField1.Value = lbl_srno.Text;
                deleterecord(HiddenField1.Value);
            }

        }
        bindgrid();
        if (count == 0)
        {
            MessageBox("Please select a row.");
        }
    }

    public void ClearInputs(ControlCollection ctrls)
    {
        foreach (Control ctrl in ctrls)
        {
            if (ctrl is TextBox)
                ((TextBox)ctrl).Text = string.Empty;
            ClearInputs(ctrl.Controls);


            if (ctrl is CheckBox)
                ((CheckBox)ctrl).Text = string.Empty;
            ClearInputs(ctrl.Controls);

            //if (ctrl is Label)
            //    ((Label)ctrl).Text = string.Empty;
            //ClearInputs(ctrl.Controls);

            if (ctrl is DropDownList)
                ((DropDownList)ctrl).ClearSelection();
            //  ClearInputs(ctrl.Controls);
        }


    }
    public void bindgrid()
    {
        try
        {
            if (con_NovaGold.State == ConnectionState.Closed)
            {
               con_NovaGold.Open();
            }
            SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.showItemClassMaster", con_NovaGold);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            gvwRecord.DataSource = dt;
            gvwRecord.DataBind();
            dt.Clear();
            sda.Dispose();
            if (con_NovaGold.State == ConnectionState.Open)
            {
               con_NovaGold.Close();
            }

        }
        catch(Exception ex)
        {

        }
    }
    protected void gvwRecord_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == System.Web.UI.WebControls.DataControlRowType.DataRow)
        {

            e.Row.Attributes.Add("style", "cursor:pointer;");
            //e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(GridView1, "Select$" + e.Row.RowIndex);
            //ScriptManager.RegisterStartupScript(Page, GetType(), "disp_confirm", "<script>a()</script>", false);
            e.Row.ToolTip = "Click to select this row.";
            // when mouse is over the row, save original color to new attribute, and change it to highlight color
            //  e.Row.Attributes.Add("onClick", String.Format("javascript:__doPostBack('gvwRecord','Select${0}')", e.Row.RowIndex));
            e.Row.Attributes.Add("onmouseover", "this.originalstyle=this.style.backgroundColor;this.style.backgroundColor='#f3ffe9'");

            // when mouse leaves the row, change the bg color to its original value  
            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalstyle;");
        }
    }
    public void addnewcontact()
    {
        string path1 = "", domain1 = "";
        try
        {
            if (con_NovaGold.State == ConnectionState.Closed)
            {
                con_NovaGold.Open();
            }
            if (fup_ItemClassImage.HasFile)
            {

                domain1 = "/IMG_ItemClass/" + fup_ItemClassImage.FileName;

                AmazonUploader myUploader = new AmazonUploader();
                string Filename = fup_ItemClassImage.FileName;
                System.IO.Stream st = fup_ItemClassImage.PostedFile.InputStream;
                bool a = myUploader.sendMyFileToS3(st, "gold.novabills.com", "IMG_ItemClass", Filename);
                if (a == false) { MessageBox("File Upload Error"); }

                //fup_DeliveryDesign1.SaveAs(Server.MapPath(path1));
            }
            //else
            //{
            //    domain1 = lblpathitemclassimage.ImageUrl;
            //}

            string str = "exec NovaGold.dbo.[InsertItemClassMaster] '" + txtitemclassdescription.Text + "','" +ddlunitid.SelectedValue+ "','" + domain1 + "','"+ddlharmoniccode.SelectedValue+"'";
            SqlCommand cmd = new SqlCommand(str, con_NovaGold);
            int x = cmd.ExecuteNonQuery();
            if (x > 0)
            {
                MessageBox("Insert successfully");
            }
            else
            {
                MessageBox("Cannot Insert same Information  ");
            }

            cmd.Dispose();
            bindgrid();
            if (con_NovaGold.State == ConnectionState.Open)
            {
                con_NovaGold.Close();
            }
        }
        catch(Exception ex)
        
        {
            MessageBox("There is network problem ");
        }
    }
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
            else
            {
                EditRecord();
                clear();
            }
        }
        catch
        {
        }
    }

    //fun to edit value
    public void EditRecord()
    {
        string path1 = "", domain1 = "";
        try
        {
            if (con_NovaGold.State == ConnectionState.Closed)
            {
               con_NovaGold.Open();
            }
            if (fup_ItemClassImage.HasFile)
            {

                domain1 = "/IMG_ItemClass/" + fup_ItemClassImage.FileName;

                AmazonUploader myUploader = new AmazonUploader();
                string Filename = fup_ItemClassImage.FileName;
                System.IO.Stream st = fup_ItemClassImage.PostedFile.InputStream;
                bool a = myUploader.sendMyFileToS3(st, "gold.novabills.com", "IMG_ItemClass", Filename);
                if (a == false) { MessageBox("File Upload Error"); }

                //fup_DeliveryDesign1.SaveAs(Server.MapPath(path1));
            }
            else
            {
                //domain1 = ImgDeliverydesign1.ImageUrl;

                domain1 = "/IMG_ItemClass/" + Path.GetFileName(ImageItemClass.ImageUrl);
            }
            SqlCommand cmd = new SqlCommand("exec NovaGold.dbo.UpdateItemClassMaster '" + ViewState["id"] + "', '" + txtitemclassdescription.Text + "','" +ddlunitid.SelectedValue + "','" + domain1 + "','"+ddlharmoniccode.SelectedValue+"'", con_NovaGold);
            int x = cmd.ExecuteNonQuery();
            if (x > 0)
            {
                MessageBox("Update successfully");
            }
            else
            {
                MessageBox("Cannot update same Information  ");
            }
            if (con_NovaGold.State == ConnectionState.Open)
            {
                con_NovaGold.Close();
            }
            bindgrid();
        }
        catch(Exception ex)
        {


        }
    }

    protected void btn_edit_cnl_Click(object sender, EventArgs e)
    {
        clear();
        System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "closeDialog();", true);
    }

    public void deleterecord(string id)
    {
        try
        {
            if (con_NovaGold.State == ConnectionState.Closed)
            {
                con_NovaGold.Open();
            }
            //  SqlCommand cmd = new SqlCommand("update FI_PLR set is_active=0 where rowid='" + ViewState["id"] + "' ", con);
            SqlCommand cmd = new SqlCommand("delete from NovaGold.dbo.ItemClassMaster  where ItemClassID='" + id + "' ", con_NovaGold);
            int x = cmd.ExecuteNonQuery();
            if (x > 0)
            {
                MessageBox("Delete successfully");
            }
            else
            {
                MessageBox("Cannot delete Information ");


            }

            if (con_NovaGold.State == ConnectionState.Open)
            {
               con_NovaGold.Close();
            }
        }
        catch
        {


        }

    }
    public void clear()
    {

        txtitemclassdescription.Text = "";
        ddlunitid.ClearSelection();
      ddlharmoniccode.ClearSelection();
     //   ddlgstcode.ClearSelection();
     //   ddlcountrycode.ClearSelection();
    }




   
}
