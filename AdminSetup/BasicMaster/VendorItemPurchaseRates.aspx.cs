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

        if (Session["login"] != null)
        {
            if (!IsPostBack)
            {
                bindgrid();
                bindItemID();
                binditemVariantid();
                // BindDeliveryDesign();
                //BindVariantID();
                Bindcurrency();
                GetDeliveryVendorBind();
                bindUnitID();

            }
        }
        else
        {
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), Guid.NewGuid().ToString("N"), "self.parent.location='../../login.aspx';", true);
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
        System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock('Vendor Item Purchase Rates', 'Button2');", true);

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

        ddlVendorContactID.ClearSelection();
        txtVendorCompany.Text = "";
        ddlItemID.ClearSelection();
        ddlItemVariantID.ClearSelection();
        ddlItemVariantID.ClearSelection();
        txtDate.Text = "";
        txtRate.Text="";
        ddlcurrency.ClearSelection();



    }
    public void bindgrid()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec VendorItemPurchaseRatesProcedure @flag='SHOW'", con);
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
        if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }
        string[] str1 = ddlVendorContactID.SelectedValue.Split('~');
        SqlCommand cmd = new SqlCommand("exec dbo.VendorItemPurchaseRatesProcedure @VendorContactID='" + str1[0] + "',@VendorCompanyComboID='" + txtVendorCompany.Text + "',@ItemID='" + ddlItemID.SelectedValue + "',@ItemVariantID='" + ddlItemVariantID.SelectedValue + "',@Currency='" + ddlcurrency.SelectedValue + "',@UnitID='" + ddlunitid.SelectedValue + "',@Rate='" + txtRate.Text + "',@DateTime='" + txtDate.Text + "' , @flag='INSERT'", con);
        int x = cmd.ExecuteNonQuery();
        if (x > 0)
        {
            MessageBox("Insert successfully");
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
        if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }
        string[] str1 = ddlVendorContactID.SelectedValue.Split('~');
        SqlCommand cmd = new SqlCommand("exec VendorItemPurchaseRatesProcedure @AutoID='" + ViewState["id"] + "',@VendorContactID='" + str1[0] + "',@VendorCompanyComboID='" + txtVendorCompany.Text + "',@ItemID='" + ddlItemID.SelectedValue + "',@ItemVariantID='" + ddlItemVariantID.SelectedValue + "',@Currency='"+ddlcurrency.SelectedValue+ "',@UnitID='"+ddlunitid.SelectedValue+ "',@Rate='"+txtRate.Text+ "',@DateTime='"+txtDate.Text+"' ,   @flag='UPDATE'", con);
        int x = cmd.ExecuteNonQuery();
        if (x > 0)
        {
            MessageBox("Update successfully");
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
    protected void btn_edit_cnl_Click(object sender, EventArgs e)
    {

        System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "closeDialog();", true);
    }

    public void GetRecord(string lbl_srno)
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec dbo.VendorItemPurchaseRatesProcedure @AutoID='" + lbl_srno + "', @flag='GET'", con);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlVendorContactID.SelectedValue = dt.Rows[0]["VendorContactID"].ToString();
            //BindVendorCompany();
            txtVendorCompany.Text = dt.Rows[0]["VendorCompanyComboID"].ToString();    
            ddlItemID.SelectedValue = dt.Rows[0]["ItemID"].ToString();
            binditemVariantid();
            ddlItemVariantID.SelectedValue = dt.Rows[0]["ItemVariantID"].ToString();
            ddlunitid.SelectedValue = dt.Rows[0]["UnitID"].ToString();
            ddlcurrency.SelectedValue = dt.Rows[0]["Currency"].ToString();
            txtDate.Text = dt.Rows[0]["DateTime"].ToString();
            txtRate.Text = dt.Rows[0]["Rate"].ToString();
            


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
            System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock('Vendor Item Purchase Rates', 'Button2');", true);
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
        SqlCommand cmd = new SqlCommand("exec dbo.VendorItemPurchaseRatesProcedure @AutoID='" + id + "', @flag='DELETE' ", con);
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


    //public void bindAccountGroup()
    //{
    //    SqlDataAdapter adp = new SqlDataAdapter(" exec dbo.[bindAccountGroup]", con);
    //    DataTable dt = new DataTable();
    //    adp.Fill(dt);
    //    if (dt.Rows.Count > 0)
    //    {
    //        ddlAccountGroup.DataSource = dt;
    //        ddlAccountGroup.DataTextField = "AccountGroupDescription";
    //        ddlAccountGroup.DataValueField = "AccountGroupID";
    //        ddlAccountGroup.DataBind();
    //    }
    //}

    //public void bindAccountClass()
    //{
    //    SqlDataAdapter adp = new SqlDataAdapter(" exec dbo.[bindAccountClass]", con);
    //    DataTable dt = new DataTable();
    //    adp.Fill(dt);
    //    if (dt.Rows.Count > 0)
    //    {
    //        ddlAccountClass.DataSource = dt;
    //        ddlAccountClass.DataTextField = "AccountClassDescription";
    //        ddlAccountClass.DataValueField = "AccountClassID";
    //        ddlAccountClass.DataBind();
    //    }
    //}

    public void bindItemID()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindItemID", con);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlItemID.DataSource = dt;
            ddlItemID.DataTextField = "ItemShortDescription";
            ddlItemID.DataValueField = "ItemID";
            ddlItemID.DataBind();

        }

    }
    public void binditemVariantid()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindItemVariant @ItemID='" + ddlItemID.SelectedValue + "'", con);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlItemVariantID.DataSource = dt;
            ddlItemVariantID.DataTextField = "ItemVariantDescription";
            ddlItemVariantID.DataValueField = "ItemVariantID";
            ddlItemVariantID.DataBind();

        }
    }

    //public void BindDeliveryDesign()
    //{
    //    SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindItemDeliverydesign", con);
    //    DataTable dt = new DataTable();
    //    sda.Fill(dt);
    //    if (dt.Rows.Count > 0)
    //    {
    //        ddlVendorContactID.DataSource = dt;
    //        ddlVendorContactID.DataTextField = "DeliveryDesignDescription";
    //        ddlVendorContactID.DataValueField = "VendorContactID";
    //        ddlVendorContactID.DataBind();

    //    }
    //    else
    //    {
    //        ddlVendorContactID.DataSource = null;
    //        ddlVendorContactID.DataBind();
    //    }
    //    dt.Clear();
    //    sda.Dispose();
    //}

    //public void BindVariantID()
    //{
    //    SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindVariantDetails", con);
    //    DataTable dt = new DataTable();
    //    sda.Fill(dt);
    //    if (dt.Rows.Count > 0)
    //    {
    //        ddlVariantID.DataSource = dt;
    //        ddlVariantID.DataTextField = "VariantDescription";
    //        ddlVariantID.DataValueField = "VariantID";
    //        ddlVariantID.DataBind();

    //    }

    //}

    protected void ddlItemID_SelectedIndexChanged(object sender, EventArgs e)
    {
        binditemVariantid();
    }

    public void Bindcurrency()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindCurrencywithoutcountry", con);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlcurrency.DataSource = dt;
            ddlcurrency.DataTextField = "currency";
            ddlcurrency.DataValueField = "currencyid";
            ddlcurrency.DataBind();


        }
    }
    //public void bindDeliveryDesignVariant()
    //{
    //    SqlDataAdapter adp = new SqlDataAdapter(" exec dbo.[bindDeliveryDesignVariant]  @VendorContactID='" + ddlVendorContactID.SelectedValue + "'", con);
    //    DataTable dt = new DataTable();
    //    adp.Fill(dt);
    //    if (dt.Rows.Count > 0)
    //    {
    //        ddlVariantID.DataSource = dt;
    //        ddlVariantID.DataTextField = "VariantDescription";
    //        ddlVariantID.DataValueField = "VendorCompanyComboID";
    //        ddlVariantID.DataBind();
    //    }
    //}
    //protected void ddlVendorContactID_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    bindDeliveryDesignVariant();
    //}

    public void GetDeliveryVendorBind()
    {
        SqlDataAdapter adp = new SqlDataAdapter("exec dbo.GetDeliveryVendorBind @CompanyID=0", con);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlVendorContactID.DataSource = dt;
            ddlVendorContactID.DataTextField = "ShortDisplayName";
            ddlVendorContactID.DataValueField = "ContactID";
            ddlVendorContactID.DataBind();
        }
    }
   
    public void bindUnitID()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.bind_Unit_id1", con);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlunitid.DataSource = dt;
            ddlunitid.DataTextField = "Unit_name";
            ddlunitid.DataValueField = "Unit_id1";
            ddlunitid.DataBind();

        }
    }

    protected void ddlVendorContactID_SelectedIndexChanged(object sender, EventArgs e)
    {
        string[] str1 = ddlVendorContactID.SelectedValue.Split('~');
        SqlDataAdapter adp = new SqlDataAdapter(" exec GetDeliveryVendorBind @CompanyID='" + str1[1] + "'", con);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            txtVendorCompany.Text = dt.Rows[0]["CompanyComboID"].ToString();
        }
    }
}

