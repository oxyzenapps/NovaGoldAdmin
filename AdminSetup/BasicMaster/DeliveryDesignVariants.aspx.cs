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
        //if (HttpContext.Current.Request.UrlReferrer.Host.ToString() == "dashboard.gold.novabills.com")
        //{
        //    bindgrid();
        //    bindDeliveryDesign();
        //    bindUnitID();
        //    bindSWUnitID();
        //}
        //else
        //{


        if (Session["login"] != null)
            {
                if (!IsPostBack)
                {
                    bindgrid();
                    bindDeliveryDesign();
                    bindUnitID();
                bindSWUnitID();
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
        System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock('Delivery Design Variants', 'Button2');", true);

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
       // txtDeliveryDesignSKUID.Text = "";
        ddlDeliveryDesign.ClearSelection();
        ddlunitid.ClearSelection();
        txtquantity.Text = "";
        txtNW.Text = "";
        txtHeight.Text = "";
        txtWidth.Text = "";
        txtHWUnit.Text = "";
        txtVariantSize.Text = "";
        VariantDescription.Text = "";
        // txtDeliveryDesignSKUID.Text = "";
        txtSW.Text = "";
        ddlSWUnitID.ClearSelection();
    }
    public void bindgrid()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec DeliveryDesignVariantsProcedure @flag='SHOW'", con);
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
        SqlCommand cmd = new SqlCommand("exec dbo.DeliveryDesignVariantsProcedure @DeliveryDesignID='" + ddlDeliveryDesign.SelectedValue + "',  @VariantDescription='" + VariantDescription.Text + "',@UnitID='" + ddlunitid.SelectedValue + "', @GW='" + txtquantity.Text.Trim() + "',@NW='" + txtNW.Text.Trim() + "',@Height='" + txtHeight.Text.Trim() + "',@Width='" + txtWidth.Text.Trim() + "',@HWUnit='" + txtHWUnit.Text.Trim() + "',@VariantSize='" + txtVariantSize.Text.Trim() + "', @SW='"+txtSW.Text.Trim()+ "',@SWUnitID='"+ddlSWUnitID.SelectedValue+"',@flag='INSERT'", con);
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
        SqlCommand cmd = new SqlCommand("exec DeliveryDesignVariantsProcedure @DeliveryDesignVariantID='" + ViewState["id"] + "',@DeliveryDesignID='" + ViewState["DeliveryDesignID"] + "', @VariantDescription='" + VariantDescription.Text + "',@UnitID='" + ddlunitid.SelectedValue + "', @GW='" + txtquantity.Text.Trim() + "',@NW='" + txtNW.Text.Trim() + "',@Height='" + txtHeight.Text.Trim() + "',@Width='" + txtWidth.Text.Trim() + "',@HWUnit='" + txtHWUnit.Text.Trim() + "',@VariantSize='" + txtVariantSize.Text.Trim() + "', @SW='" + txtSW.Text.Trim() + "',@SWUnitID='" + ddlSWUnitID.SelectedValue + "', @flag='UPDATE'", con);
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

    public void GetRecord(string lbl_srno, string lbl_DeliveryDesignID)
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec dbo.DeliveryDesignVariantsProcedure @DeliveryDesignVariantID='" + lbl_srno + "',@DeliveryDesignID='" + lbl_DeliveryDesignID + "', @flag='GET'", con);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlDeliveryDesign.SelectedValue = dt.Rows[0]["DeliveryDesignID"].ToString();
           // BindDeliveryDesignSKUID();
           // txtDeliveryDesignSKUID.Text = dt.Rows[0]["DeliveryDesignSKUID"].ToString();
            VariantDescription.Text = dt.Rows[0]["VariantDescription"].ToString();
            txtquantity.Text = dt.Rows[0]["Quntity"].ToString();
            ddlunitid.SelectedValue = dt.Rows[0]["UnitID"].ToString();
            txtNW.Text = dt.Rows[0]["NW"].ToString();
            txtHeight.Text = dt.Rows[0]["Height"].ToString();
            txtWidth.Text = dt.Rows[0]["Width"].ToString();
            txtHWUnit.Text = dt.Rows[0]["HWUnit"].ToString();
            txtVariantSize.Text = dt.Rows[0]["VariantSize"].ToString();
            txtSW.Text = dt.Rows[0]["SW"].ToString();
            ddlSWUnitID.SelectedValue = dt.Rows[0]["SWUnitID"].ToString();

        }

        ViewState["id"] = lbl_srno.ToString();
        ViewState["DeliveryDesignID"] = lbl_DeliveryDesignID.ToString();

        UpdatePanel2.Update();
    }

    void header1_editrecord(object sender, EventArgs e)
    {
        int count = 0;
        for (int i = 0; i < gvwRecord.Rows.Count; i++)
        {
            CheckBox chkmarks = (CheckBox)(gvwRecord.Rows[i].FindControl("cbselectrow"));

            Label lbl_srno = (Label)(gvwRecord.Rows[i].FindControl("lbl_srno"));
            Label lbl_DeliveryDesignID = (Label)(gvwRecord.Rows[i].FindControl("lbl_DeliveryDesignID"));

            if (chkmarks.Checked)
            {
                count = count + 1;
                HiddenField1.Value = lbl_srno.Text;
                HiddenField3.Value = lbl_DeliveryDesignID.Text;
            }

        }
        if (count == 1)
        {
            GetRecord(HiddenField1.Value, HiddenField3.Value);
            btn_save.Text = "Update";
            System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock('Delivery Design Variants', 'Button2');", true);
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
            Label lbl_DeliveryDesignID = (Label)(gvwRecord.Rows[i].FindControl("lbl_DeliveryDesignID"));
            if (chkmarks.Checked)
            {
                count = count + 1;
                HiddenField1.Value = lbl_srno.Text;
                HiddenField3.Value = lbl_DeliveryDesignID.Text;
                deleterecord(HiddenField1.Value, HiddenField3.Value);
            }
        }
        bindgrid();
        if (count == 0)
        {
            MessageBox("Please select a row.");
        }
    }

    public void deleterecord(string id, string lbl_DeliveryDesignID)
    {
        if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }
        SqlCommand cmd = new SqlCommand("exec dbo.DeliveryDesignVariantsProcedure @DeliveryDesignVariantID='" + id + "',@DeliveryDesignID='" + lbl_DeliveryDesignID + "', @flag='DELETE' ", con);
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

    //public void BindVariantDescription()
    //{
    //    SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindVariantDetails", con);
    //    DataTable dt = new DataTable();
    //    sda.Fill(dt);
    //    if (dt.Rows.Count > 0)
    //    {
    //        ddlVariantDescription.DataSource = dt;
    //        ddlVariantDescription.DataTextField = "VariantDescription";
    //        ddlVariantDescription.DataValueField = "VariantDescription";
    //        ddlVariantDescription.DataBind();

    //    }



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
    //public void BindDeliveryDesignSKUID()
    //{
    //    SqlDataAdapter adp = new SqlDataAdapter(" exec BindDeliveryDesignSKUID @DeliveryDesignID='" + ddlDeliveryDesign.SelectedValue + "'", con);
    //    DataTable dt = new DataTable();
    //    adp.Fill(dt);
    //    if (dt.Rows.Count > 0)
    //    {
    //        txtDeliveryDesignSKUID.Text = dt.Rows[0]["DeliveryDesignSKUID"].ToString();
    //    }
    //}
    //protected void ddlDeliveryDesign_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    BindDeliveryDesignSKUID();


    //}

    public void bindSWUnitID()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.bind_Unit_id1", con);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlSWUnitID.DataSource = dt;
            ddlSWUnitID.DataTextField = "Unit_name";
            ddlSWUnitID.DataValueField = "Unit_id1";
            ddlSWUnitID.DataBind();

        }

    }


    protected void btn_AutoVariant_Click(object sender, EventArgs e)
    {
        ViewState["id"] = null;
        UpdatePanel2.Update();
       // Session["AssociateRecordID"] = null;
        Response.Redirect("AddDeliveryDesignAutoVariant.aspx");

    }


   
}







