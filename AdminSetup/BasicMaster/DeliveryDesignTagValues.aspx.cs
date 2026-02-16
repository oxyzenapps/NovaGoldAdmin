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


public partial class AdminSetup_Setting_contact_type : System.Web.UI.Page
{
    //SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["meracrm"].ToString());
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["NovaGold"].ToString());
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

        if (HttpContext.Current.Request.UrlReferrer.Host.ToString() == "dashboard.gold.novabills.com")
        {
            bindgrid();
            bindDeliveryTagvaluess();
            bindSizeCategoryID();
        }
        else
        {


            if (Session["login"] != null)
            {
                if (!IsPostBack)
                {
                    bindgrid();
                    bindDeliveryTagvaluess();
                    bindSizeCategoryID();


                }
            }
            else
            {
                this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), Guid.NewGuid().ToString("N"), "self.parent.location='../../login.aspx';", true);
            }
        }
    }

    void header1_addnew(object sender, EventArgs e)
    {

        ClearInputs(Page.Controls);
        ViewState["id"] = null;
        //HiddenField1.Value = null;
        UpdatePanel2.Update();
        btn_save.Text = "Save";
        bindgrid();
          System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock('Delivery Design Tag values', 'Button2');", true);

    }

    void header1_reloadframe(object sender, EventArgs e)
    {

        Response.Redirect(Page.Request.RawUrl);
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
    public void clear()
    {
        txtTagValue.Text = "";
        ddltagtypevalue.ClearSelection();
        ddlSizes.ClearSelection();
        ddlSizeCategory.ClearSelection();
        ddlParentTagValue.ClearSelection();
        txtRangeEnd.Text = "";
        txtRangeStart.Text = "";
        txtSortOrder.Text = "";
    }
    public void bindgrid()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec DeliveryDesignTagvaluesProdecure @flag='SHOW'", con);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        gvwRecord.DataSource = dt;
        gvwRecord.DataBind();
        dt.Clear();
        sda.Dispose();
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
            // e.Row.Attributes.Add("onClick", String.Format("javascript:__doPostBack('gvwRecord','Select${0}')", e.Row.RowIndex));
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

            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (fup_DeliveryDesign1.HasFile)
            {

                domain1 = "/IMG_DeliveryDesignTagValues/" + fup_DeliveryDesign1.FileName;

                AmazonUploader myUploader = new AmazonUploader();
                string Filename = fup_DeliveryDesign1.FileName;
                System.IO.Stream st = fup_DeliveryDesign1.PostedFile.InputStream;
                bool a = myUploader.sendMyFileToS3(st, "gold.novabills.com", "IMG_DeliveryDesignTagValues", Filename);
                if (a == false) { MessageBox("File Upload Error"); }

                //fup_DeliveryDesign1.SaveAs(Server.MapPath(path1));
            }

            if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }
        SqlCommand cmd = new SqlCommand("exec NovaGold.dbo.DeliveryDesignTagvaluesProdecure @TagTypeID='" + ddltagtypevalue.SelectedValue + "',@TagValue='" + (txtTagValue.Text).Replace("'","`") + "',@ParentTagValueID='" + ddlParentTagValue.SelectedValue + "',@RangeStart='" + txtRangeStart.Text+ "',@RangeEnd='"+ txtRangeEnd.Text + "',@ImageUrl='" + domain1 + "',@Sizes='"+ddlSizes.SelectedValue+ "',@SizeCategoryID='" + ddlSizeCategory.SelectedValue + "',@SortOrder='" + txtSortOrder.Text + "', @flag='INSERT'", con);
        int x = cmd.ExecuteNonQuery();
        if (x > 0)
        {
            MessageBox("Insert successfully");
            System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "closeDialog();", true);
        }
        else
        {
            MessageBox("Cannot Insert same Information ");
        }

        cmd.Dispose();
        bindgrid();


        if (con.State == ConnectionState.Open)
        {
            con.Close();
        }
    }
        catch (Exception ex)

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

    //fun to edit value
    public void EditRecord()
    {

        string path1 = "", domain1 = "";
        try
        {
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (fup_DeliveryDesign1.HasFile)
            {
                domain1 = "/IMG_DeliveryDesignTagValues/" + fup_DeliveryDesign1.FileName;

                AmazonUploader myUploader = new AmazonUploader();
                string Filename = fup_DeliveryDesign1.FileName;
                System.IO.Stream st = fup_DeliveryDesign1.PostedFile.InputStream;
                bool a = myUploader.sendMyFileToS3(st, "gold.novabills.com", "IMG_DeliveryDesignTagValues", Filename);
                if (a == false) { MessageBox("File Upload Error"); }

                //fup_DeliveryDesign1.SaveAs(Server.MapPath(path1));
            }
            else if (lblImage.ImageUrl != "")
            {
                domain1 = "/IMG_DeliveryDesignTagValues/" + System.IO.Path.GetFileName(lblImage.ImageUrl);

            }
            else
            {
                domain1 = "";
            }
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            SqlCommand cmd = new SqlCommand("exec DeliveryDesignTagvaluesProdecure @TagValueID='" + ViewState["id"] + "',@TagTypeID='" + ddltagtypevalue.SelectedValue + "',@TagValue='" + (txtTagValue.Text).Replace("'", "`") + "',@ParentTagValueID='" + ddlParentTagValue.SelectedValue + "',@RangeStart='" + txtRangeStart.Text + "',@RangeEnd='" + txtRangeEnd.Text + "',@ImageUrl='" + domain1 + "',@Sizes='" + ddlSizes.SelectedValue + "',@SizeCategoryID='" + ddlSizeCategory.SelectedValue + "',@SortOrder='" + txtSortOrder.Text + "', @flag='UPDATE'", con);
            int x = cmd.ExecuteNonQuery();
            if (x > 0)
            {
                MessageBox("Update successfully");
                System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "closeDialog();", true);
            }
            else
            {
                MessageBox("Cannot update same Information");
            }
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
            bindgrid();


        }
        catch (Exception ex)

        {
            MessageBox("There is network problem ");
        }
    }

    protected void btn_edit_cnl_Click(object sender, EventArgs e)
    {

        System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "closeDialog();", true);
    }

    public void GetRecord(string lbl_srno)
    {
        string path1 = "", domain1 = "";

        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.DeliveryDesignTagvaluesProdecure @TagValueID='" + lbl_srno + "', @flag='GET'", con);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddltagtypevalue.SelectedValue = dt.Rows[0]["TagTypeID"].ToString();
            txtTagValue.Text = dt.Rows[0]["TagValue"].ToString();
            bindDeliveryParentTagvaluess();
            ddlParentTagValue.SelectedValue = dt.Rows[0]["ParentTagValueID"].ToString();
            txtRangeStart.Text = dt.Rows[0]["RangeStart"].ToString();
            txtRangeEnd.Text = dt.Rows[0]["RangeEnd"].ToString();
            lblImage.ImageUrl = dt.Rows[0]["ImageUrl"].ToString();
            txtSortOrder.Text= dt.Rows[0]["SortOrder"].ToString();
            ddlSizeCategory.SelectedValue = dt.Rows[0]["SizeCategoryID"].ToString();
            ddlSizes.SelectedValue = dt.Rows[0]["Sizes"].ToString();

        }
        ViewState["id"] = lbl_srno.ToString();
        UpdatePanel2.Update();
    }

    void header1_editrecord(object sender, EventArgs e)
    {
        int count = 0;
        for (int i = 0; i < gvwRecord.Rows.Count; i++)
        {
            CheckBox chkmarks = (CheckBox)(gvwRecord.Rows[i].FindControl("cbselectrow"));

            Label lbl_srno = (Label)(gvwRecord.Rows[i].FindControl("lbl_srno"));
            Label lblContactTypeName = (Label)(gvwRecord.Rows[i].FindControl("lblContactTypeName"));

            if (chkmarks.Checked)
            {
                count = count + 1;
                HiddenField1.Value = lbl_srno.Text;
                //HiddenField2.Value = lblContactTypeName.Text;
            }

        }
        if (count == 1)
        {
            GetRecord(HiddenField1.Value);
            btn_save.Text = "Update";
            System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock('Delivery Design Tag values', 'Button2');", true);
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

    public void deleterecord(string id)
    {
        if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }
        SqlCommand cmd = new SqlCommand("exec NovaGold.dbo.DeliveryDesignTagvaluesProdecure @TagValueID='" + id + "', @flag='DELETE' ", con);
        int x = cmd.ExecuteNonQuery();
        if (x > 0)
        {
            MessageBox("Delete successfully");

        }
        else
        {
            MessageBox("Cannot delete FI Charges Type");
        }
        if (con.State == ConnectionState.Open)
        {
            con.Close();
        }
    }

    public void searchjs()
    {
        System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "s1h9l", "$(document).ready(function () { $('#gvwRecord tbody').before('<thead><tr></tr></thead><tfoot><tr></tr></tfoot>'); $('#gvwRecord thead tr,#gvwRecord tfoot tr').append($('#gvwRecord th')); $('#gvwRecord tbody tr:first').remove(); $('#gvwRecord tfoot th').each(function () { var title = $(this).text(); $(this).html('<input type=text placeholder=Search ' + title + ' />'); }); var table = $('#gvwRecord').DataTable({stateSave: false}); table.columns().every(function () { var that = this; $('input', this.footer()).on('keyup change', function () { if (that.search() !== this.value) { that .search(this.value) .draw(); } }); }); });", true);
    }

    protected void Page_LoadComplete(object sender, EventArgs e)
    {
        searchjs();
    }
    public void bindDeliveryTagvaluess()
    {
        SqlDataAdapter adp = new SqlDataAdapter(" exec bindDeliveryTagvaluess", con);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddltagtypevalue.DataSource = dt;
            ddltagtypevalue.DataTextField = "TagTypeDescription";
            ddltagtypevalue.DataValueField = "TagTypeID";
            ddltagtypevalue.DataBind();
        }
    }
    public void bindDeliveryParentTagvaluess()
    {
        SqlDataAdapter adp = new SqlDataAdapter(" exec bindDeliveryParentTagvaluess @TagTypeID="+ddltagtypevalue.SelectedValue+"", con);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlParentTagValue.DataSource = dt;
            ddlParentTagValue.DataTextField = "TagValue";
            ddlParentTagValue.DataValueField = "ParentTagValueID";
            ddlParentTagValue.DataBind();
        }
    }


    protected void ddltagtypevalue_SelectedIndexChanged(object sender, EventArgs e)
    {
        bindDeliveryParentTagvaluess();
    }

    public void bindSizeCategoryID()
    {
        SqlDataAdapter adp = new SqlDataAdapter(" exec bindSizeCategory", con);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlSizeCategory.DataSource = dt;
            ddlSizeCategory.DataTextField = "SizeCategory";
            ddlSizeCategory.DataValueField = "SizeCategoryID";
            ddlSizeCategory.DataBind();
        }
    }
}
