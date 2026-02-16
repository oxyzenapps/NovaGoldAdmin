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
                bindDeliveryDesignID();
                bindvendorlabourChargesClass();
                bindcustomerlabourChargesClass();
                bindcurrency();
                BindDeliveryDesignClass();
                BindCustomerChannel();
                GetDeliveryVendorBind();
                //   bindvendorCompanycomboid();


            }
        }
        else
        {
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), Guid.NewGuid().ToString("N"), "self.parent.location='../../login.aspx';", true);
        }
    }
   


    //public void bindvendorCompanycomboid()
    //{
    //    SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindCompanyComboID", con_NovaGold);
    //    DataTable dt = new DataTable();
    //    sda.Fill(dt);
    //    if (dt.Rows.Count > 0)
    //    {
    //     ddlvendorcompanycomboid.DataSource = dt;
    //        ddlvendorcompanycomboid.DataTextField = "ShortDisplayName";
    //        ddlvendorcompanycomboid.DataValueField = "CompanyComboID";
    //        ddlvendorcompanycomboid.DataBind();

    //    }
    //    else
    //    {
    //        ddlvendorcompanycomboid.DataSource = null;
    //        ddlvendorcompanycomboid.DataBind();
    //    }
    //    dt.Clear();
    //    sda.Dispose();
    //}
    public void bindDeliveryDesignID()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindItemDeliverydesign", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
          ddldeliverydesign.DataSource = dt;
            ddldeliverydesign.DataTextField = "DeliveryDesignDescription";
            ddldeliverydesign.DataValueField = "DeliveryDesignID";
            ddldeliverydesign.DataBind();

        }
        else
        {
            ddldeliverydesign.DataSource = null;
            ddldeliverydesign.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }
    public void bindcurrency()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindCurrencywithoutcountry", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlcurrency.DataSource = dt;
            ddlcurrency.DataTextField = "currency";
            ddlcurrency.DataValueField = "currencyid";
            ddlcurrency.DataBind();

        }
        else
        {
            ddlcurrency.DataSource = null;
            ddlcurrency.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }
    public void bindvendorlabourChargesClass()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindLabourChargesGroup", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
           ddlvendorlabourchargesclass.DataSource = dt;
            ddlvendorlabourchargesclass.DataTextField = "LaborChargesGroupDescription";
            ddlvendorlabourchargesclass.DataValueField = "LaborChargesGroupID";
            ddlvendorlabourchargesclass.DataBind();

        }
        else
        {
            ddlvendorlabourchargesclass.DataSource = null;
            ddlvendorlabourchargesclass.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }

    public void bindcustomerlabourChargesClass()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindLabourChargesGroup", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlcustomerlabourchargesclass.DataSource = dt;
            ddlcustomerlabourchargesclass.DataTextField = "LaborChargesGroupDescription";
            ddlcustomerlabourchargesclass.DataValueField = "LaborChargesGroupID";
            ddlcustomerlabourchargesclass.DataBind();

        }
        else
        {
            ddlcustomerlabourchargesclass.DataSource = null;
            ddlcustomerlabourchargesclass.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }

    public void BindCustomerChannel()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindCustomerChannel", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlCustomerChannelID.DataSource = dt;
            ddlCustomerChannelID.DataTextField = "CustomerChannelDescription";
            ddlCustomerChannelID.DataValueField = "CustomerChannelID";
            ddlCustomerChannelID.DataBind();

        }
        else
        {
            ddlCustomerChannelID.DataSource = null;
            ddlCustomerChannelID.DataBind();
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

        clear();
        ViewState["id"] = null;
        //HiddenField1.Value = null;
        UpdatePanel2.Update();
        btn_save.Text = "Save";
        bindgrid();
        System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock('Item Making Labour Charges', 'Button2');", true);

    }

    void header1_reloadframe(object sender, EventArgs e)
    {

        Response.Redirect(Page.Request.RawUrl);
    }


    void header1_editrecord(object sender, EventArgs e)
    {

        int count = 0;
        for (int i = 0; i < gvwRecord.Rows.Count; i++)
        {
            CheckBox chkmarks = (CheckBox)(gvwRecord.Rows[i].FindControl("cbselectrow"));
        
            Label lbl_srno = (Label)(gvwRecord.Rows[i].FindControl("lbl_srno"));
            Label lblitemvariantid = (Label)(gvwRecord.Rows[i].FindControl("lblitemvariantid"));
         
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
            System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock('Item making Labour Charges', 'Button2');", true);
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
        SqlDataAdapter adp = new SqlDataAdapter(" exec NovaGold.dbo.GetItemLabourCharges  @ItemMakingLabourChargesID='" + lbl_srno.ToString() + "'",con_NovaGold);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddldeliverydesign.SelectedValue = dt.Rows[0]["DeliveryDesignID"].ToString();
            ddlDeliveryDesignClassID.SelectedValue = dt.Rows[0]["DeliveryDesignClassID"].ToString();
            ddlcurrency.SelectedValue = dt.Rows[0]["Currency"].ToString();
          ddlvendorlabourchargesclass.SelectedValue = dt.Rows[0]["VendorLabourChargesGroupID"].ToString();
          ddlcustomerlabourchargesclass.SelectedValue = dt.Rows[0]["CustomerLabourChargesGroupID"].ToString();
            ddlCustomerChannelID.SelectedValue = dt.Rows[0]["CustomerChannelID"].ToString();
            ddlVendorContactID.SelectedValue = dt.Rows[0]["VendorContactID"].ToString();
            //BindVendorCompany();
            txtVendorCompany.Text = dt.Rows[0]["VendorCompanyComboID"].ToString();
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
            SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.showItemmakingLabourCharges", con_NovaGold);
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
        try
        {
            if (con_NovaGold.State == ConnectionState.Closed)
            {
                con_NovaGold.Open();
            }
            //string[] Id = txtvendorid.Text.Split(':');
            string[] str1 = ddlVendorContactID.SelectedValue.Split('~');
            string str = "exec NovaGold.dbo.[InsertItemMakingLabourCharges] @ItemMakingLabourChargesID='" + ViewState["id"] + "',@DeliveryDesignID='" + ddldeliverydesign.SelectedValue + "', @DeliveryDesignClassID='" + ddlDeliveryDesignClassID.SelectedValue + "',@Currency='" + ddlcurrency.SelectedValue + "',@VendorLabourChargesGroupID='" + ddlvendorlabourchargesclass.SelectedValue + "',@CustomerLabourChargesGroupID='" + ddlcustomerlabourchargesclass.SelectedValue + "',@CustomerChannelID='"+ddlCustomerChannelID.SelectedValue+ "',@VendorContactID='" + str1[0] + "', @VendorCompanyComboID='" + txtVendorCompany.Text.Trim() + "'";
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
        try
        {
            if (con_NovaGold.State == ConnectionState.Closed)
            {
               con_NovaGold.Open();
            }
            //string[] Id = txtvendorid.Text.Split(':');
            string[] str1 = ddlVendorContactID.SelectedValue.Split('~');
            SqlCommand cmd = new SqlCommand("exec NovaGold.dbo.UpdateItemMakingLabourCharges @ItemMakingLabourChargesID='" + ViewState["id"] + "',@DeliveryDesignID='" + ddldeliverydesign.SelectedValue + "', @DeliveryDesignClassID='" + ddlDeliveryDesignClassID.SelectedValue + "',@Currency='" + ddlcurrency.SelectedValue + "',@VendorLabourChargesGroupID='" + ddlvendorlabourchargesclass.SelectedValue + "',@CustomerLabourChargesGroupID='" + ddlcustomerlabourchargesclass.SelectedValue + "',@CustomerChannelID='" + ddlCustomerChannelID.SelectedValue + "',@VendorContactID='" + str1[0] + "', @VendorCompanyComboID='" + txtVendorCompany.Text.Trim() + "'", con_NovaGold);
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
            SqlCommand cmd = new SqlCommand("delete from NovaGold.dbo.ItemLabourCharges  where ItemMakingLabourChargesID='" + id + "' ", con_NovaGold);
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
        catch(Exception ex)
        {
            MessageBox("Some Network Problem.... ");

        }

    }
    public void BindDeliveryDesignClass()
    {
        SqlDataAdapter adp = new SqlDataAdapter(" exec dbo.[BindDeliveryDesignClass]", con_NovaGold);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlDeliveryDesignClassID.DataSource = dt;
            ddlDeliveryDesignClassID.DataTextField = "DeliveryDesignClassName";
            ddlDeliveryDesignClassID.DataValueField = "DeliveryDesignClassID";
            ddlDeliveryDesignClassID.SelectedValue = null;
            ddlDeliveryDesignClassID.DataBind();
        }
    }

    public void GetDeliveryVendorBind()
    {
        SqlDataAdapter adp = new SqlDataAdapter(" exec dbo.GetDeliveryVendorBind @CompanyID=0", con_NovaGold);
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
    //public void BindVendorCompany()
    //{
    //    SqlDataAdapter adp = new SqlDataAdapter(" exec bindDeliveryVendorCompany @ContactID='" + ddlVendorContactID.SelectedValue + "'", con);
    //    DataTable dt = new DataTable();
    //    adp.Fill(dt);
    //    if (dt.Rows.Count > 0)
    //    {
    //        txtVendorCompany.Text = dt.Rows[0]["CompanyComboID"].ToString();
    //    }
    //}

    protected void ddlVendorContactID_SelectedIndexChanged1(object sender, EventArgs e)
    {
        string[] str = ddlVendorContactID.SelectedValue.Split('~');
        SqlDataAdapter adp = new SqlDataAdapter(" exec GetDeliveryVendorBind @CompanyID='" + str[1] + "'", con_NovaGold);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            txtVendorCompany.Text = dt.Rows[0]["CompanyComboID"].ToString();
        }
    }
    public void clear()
    {

       ddlcustomerlabourchargesclass.ClearSelection();
     ddldeliverydesign.ClearSelection();
        ddlcurrency.ClearSelection();
        ddlvendorlabourchargesclass.ClearSelection();
        ddlDeliveryDesignClassID.ClearSelection();
        ddlCustomerChannelID.ClearSelection();
        ddlVendorContactID.ClearSelection();
        txtVendorCompany.Text = "";


    }
}
