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
        //if (HttpContext.Current.Request.UrlReferrer.Host.ToString() == "dashboard.gold.novabills.com")
        //{
        //    bindgrid();
        //    bindItemID();
        //    bindDeliveryDesignClass();
        //    //bindUnitID();
        //    GetDeliveryVendorBind();
        //    //BindVendorCompany();
        //    GetDeliveryDesignBillingType();
        //}
        //else
        //{
            if (Session["login"] != null)
            {
                if (!IsPostBack)
                {

                    bindgrid();
                    bindItemID();
                    bindDeliveryDesignClass();
                    //bindUnitID();
                    GetDeliveryVendorBind();
                    // BindVendorCompany();
                    GetDeliveryDesignBillingType();
                BindDeliveryDesignInvoiceTypeID();
                }
            }
            else
            {
                this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), Guid.NewGuid().ToString("N"), "self.parent.location='../../login.aspx';", true);
            }



        }
    
    public void bindItemID()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindItemID", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlitemid.DataSource = dt;
            ddlitemid.DataTextField = "ItemShortDescription";
            ddlitemid.DataValueField = "ItemID";
            ddlitemid.DataBind();

        }
        else
        {
            ddlitemid.DataSource = null;
            ddlitemid.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }

    public void binditemVariantid()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindItemVariant '" + ddlitemid.SelectedValue + "'", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlitemvariantid.DataSource = dt;
            ddlitemvariantid.DataTextField = "ItemVariantDescription";
            ddlitemvariantid.DataValueField = "ItemVariantID";
            ddlitemvariantid.DataBind();

        }
        else
        {
            ddlitemvariantid.DataSource = null;
            ddlitemvariantid.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }
    //public void bindUnitID()
    //{
    //    SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.bind_Unit_id1", con_NovaGold);
    //    DataTable dt = new DataTable();
    //    sda.Fill(dt);
    //    if (dt.Rows.Count > 0)
    //    {
    //        ddlunitid.DataSource = dt;
    //        ddlunitid.DataTextField = "Unit_name";
    //        ddlunitid.DataValueField = "Unit_id1";
    //        ddlunitid.DataBind();

    //    }
    //    else
    //    {
    //        ddlunitid.DataSource = null;
    //        ddlunitid.DataBind();
    //    }
    //    dt.Clear();
    //    sda.Dispose();
    //}

    public void bindDeliveryDesignClass()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindDeliveryDesignClass ", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddldeliverydesign.DataSource = dt;
            ddldeliverydesign.DataTextField = "DeliveryDesignClassName";
            ddldeliverydesign.DataValueField = "DeliveryDesignClassID";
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
        System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock('Delivery Design', 'Button2');", true);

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
            System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock('Delivery Design', 'Button2');", true);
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
        SqlDataAdapter adp = new SqlDataAdapter(" exec NovaGold.dbo.GetallDeliveryDesigns'" + lbl_srno.ToString() + "'", con_NovaGold);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            txtdesigndescription.Text = dt.Rows[0]["DeliveryDesignDescription"].ToString();
            ddldeliverydesign.SelectedValue = dt.Rows[0]["DeliveryDesignClassID"].ToString();
            ddlitemid.SelectedValue = dt.Rows[0]["ItemID"].ToString();
            binditemVariantid();
            ddlitemvariantid.SelectedValue = dt.Rows[0]["ItemVariantID"].ToString();
            //txtquantity.Text = dt.Rows[0]["Quntity"].ToString();
            //ddlunitid.SelectedValue = dt.Rows[0]["UnitID"].ToString();
          
            //txtNW.Text = dt.Rows[0]["NW"].ToString();
            //txtHeight.Text = dt.Rows[0]["Height"].ToString();
            //txtWidth.Text = dt.Rows[0]["Width"].ToString();
            //txtHWUnit.Text = dt.Rows[0]["HWUnit"].ToString();
            ddlVendorContactID.SelectedValue= dt.Rows[0]["VendorContactID"].ToString();
            //BindVendorCompany();
            txtVendorCompany.Text = dt.Rows[0]["VendorCompanyComboID"].ToString();
            ddlDeliveryDesignInvoiceTypeID.SelectedValue = dt.Rows[0]["DeliveryDesignInvoiceTypeID"].ToString();
            ddlDDBType.SelectedValue = dt.Rows[0]["DeliveryDesignBillingTypeID"].ToString();
            txtDeliveryDesignSKUID.Text = dt.Rows[0]["DeliveryDesignSKUID"].ToString();

            ViewState["id"] = lbl_srno.ToString();






        }
        UpdatePanel2.Update();
    }
    //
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
            SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.showdeliveryDesign", con_NovaGold);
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
        catch (Exception ex)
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
            //if (fup_DeliveryDesign1.HasFile)
            //{

            //    domain1 = "/IMG_DeliveryDesign1/" + fup_DeliveryDesign1.FileName;

            //    AmazonUploader myUploader = new AmazonUploader();
            //    string Filename = fup_DeliveryDesign1.FileName;
            //    System.IO.Stream st = fup_DeliveryDesign1.PostedFile.InputStream;
            //    bool a = myUploader.sendMyFileToS3(st, "gold.novabills.com", "IMG_DeliveryDesign1", Filename);
            //    if (a == false) { MessageBox("File Upload Error"); }

            //    //fup_DeliveryDesign1.SaveAs(Server.MapPath(path1));
            //}
            //if (fup_DeliveryDesign2.HasFile)
            //{

            //    domain2 = "/IMG_DeliveryDesign2/" + fup_DeliveryDesign2.FileName;

            //    AmazonUploader myUploader = new AmazonUploader();
            //    string Filename = fup_DeliveryDesign2.FileName;
            //    System.IO.Stream st = fup_DeliveryDesign2.PostedFile.InputStream;
            //    bool a = myUploader.sendMyFileToS3(st, "gold.novabills.com", "IMG_DeliveryDesign2", Filename);
            //    if (a == false) { MessageBox("File Upload Error"); }


            //    // fup_DeliveryDesign2.SaveAs(Server.MapPath(path2));
            //}


            string[] str1 = ddlVendorContactID.SelectedValue.Split('~');
            string str = "exec NovaGold.dbo.[InsertDeliveryDesigns] '" + ddlitemid.SelectedValue + "','" + ddlitemvariantid.SelectedValue + "','" + ddldeliverydesign.SelectedValue + "','" + (txtdesigndescription.Text).Replace("'", "`") + "','"+ txtDeliveryDesignSKUID.Text.Trim()+ "','" + str1[0] + "','" + txtVendorCompany.Text + "','" + ddlDDBType.SelectedValue + "','" + ddlDeliveryDesignInvoiceTypeID.SelectedValue + "'";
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
        //string path1 = "", domain1 = "";
        //string path2 = "", domain2 = "";
        try
        {
            if (con_NovaGold.State == ConnectionState.Closed)
            {
                con_NovaGold.Open();
                //}
                //if (fup_DeliveryDesign1.HasFile)
                //{

                //    domain1 = "/IMG_DeliveryDesign1/" + fup_DeliveryDesign1.FileName;

                //    AmazonUploader myUploader = new AmazonUploader();
                //    string Filename = fup_DeliveryDesign1.FileName;
                //    System.IO.Stream st = fup_DeliveryDesign1.PostedFile.InputStream;
                //    bool a = myUploader.sendMyFileToS3(st, "gold.novabills.com", "IMG_DeliveryDesign1", Filename);
                //    if (a == false) { MessageBox("File Upload Error"); }

                //    //fup_DeliveryDesign1.SaveAs(Server.MapPath(path1));
                //}
                //else
                //{
                //    //domain1 = ImgDeliverydesign1.ImageUrl;

                //    domain1= "/IMG_DeliveryDesign1/"+ Path.GetFileName(lblDeliverydesign1.Text);
                //}
                //if (fup_DeliveryDesign2.HasFile)
                //{

                //    domain2 = "/IMG_DeliveryDesign2/" + fup_DeliveryDesign2.FileName;

                //    AmazonUploader myUploader = new AmazonUploader();
                //    string Filename = fup_DeliveryDesign2.FileName;
                //    System.IO.Stream st = fup_DeliveryDesign2.PostedFile.InputStream;
                //    bool a = myUploader.sendMyFileToS3(st, "gold.novabills.com", "IMG_DeliveryDesign2", Filename);
                //    if (a == false) { MessageBox("File Upload Error"); }


                //    // fup_DeliveryDesign2.SaveAs(Server.MapPath(path2));
                //}

                //else
                //{
                //    domain2 = "/IMG_DeliveryDesign2/" + Path.GetFileName(lblDeliverydesign2.Text);
                //  //  domain2 = ImgDeliverydesign2.ImageUrl;
                //}

                string[] str1 = ddlVendorContactID.SelectedValue.Split('~');
                SqlCommand cmd = new SqlCommand("exec NovaGold.dbo.UpdateDeliveryDesign '" + ViewState["id"] + "', '" + ddlitemid.SelectedValue + "','" + ddlitemvariantid.SelectedValue + "','" + ddldeliverydesign.SelectedValue + "','" + (txtdesigndescription.Text).Replace("'", "`") + "','" + txtDeliveryDesignSKUID.Text.Trim() + "','" + str1[0] + "','"+txtVendorCompany.Text+"','" + ddlDDBType.SelectedValue + "','" + ddlDeliveryDesignInvoiceTypeID.SelectedValue + "'", con_NovaGold);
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
        }
        catch (Exception ex)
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
            SqlCommand cmd = new SqlCommand("delete from NovaGold.dbo.DeliveryDesigns  where DeliveryDesignID='" + id + "' ", con_NovaGold);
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

        txtdesigndescription.Text = "";
        ddldeliverydesign.ClearSelection();
        //txtimgname1.Text = "";
        //txtimgname2.Text = "";
        ddlitemvariantid.ClearSelection();
        ddlitemid.ClearSelection();
        //ddlunitid.ClearSelection();
        //txtquantity.Text = "";
        //txtNW.Text = "";
        //txtHeight.Text = "";
        //txtWidth.Text = "";
        //txtHWUnit.Text= "";
        ddlVendorContactID.ClearSelection();
        txtVendorCompany.Text = "";
        ddlDeliveryDesignInvoiceTypeID.ClearSelection();
        ddlDDBType.ClearSelection();
        txtDeliveryDesignSKUID.Text = "";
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

    public void GetDeliveryDesignBillingType()
    {
        SqlDataAdapter adp = new SqlDataAdapter(" exec dbo.GetDeliveryDesignBillingType", con_NovaGold);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlDDBType.DataSource = dt;
            ddlDDBType.DataTextField = "DeliveryDesignBillingTypeDescription";
            ddlDDBType.DataValueField = "DeliveryDesignBillingTypeID";
            ddlDDBType.DataBind();
        }
    }

    public void BindDeliveryDesignInvoiceTypeID()
    {
        SqlDataAdapter adp = new SqlDataAdapter(" exec dbo.GetDeliveryDesignBillingType", con_NovaGold);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlDeliveryDesignInvoiceTypeID.DataSource = dt;
            ddlDeliveryDesignInvoiceTypeID.DataTextField = "DeliveryDesignBillingTypeDescription";
            ddlDeliveryDesignInvoiceTypeID.DataValueField = "DeliveryDesignBillingTypeID";
            ddlDeliveryDesignInvoiceTypeID.DataBind();
        }
    }
    //public void BindVendorCompany()
    //{
    //    SqlDataAdapter adp = new SqlDataAdapter(" exec bindDeliveryVendorCompany @ContactID='" + ddlVendorContactID.SelectedValue + "'", con_NovaGold);
    //    DataTable dt = new DataTable();
    //    adp.Fill(dt);
    //    if (dt.Rows.Count > 0)
    //    {
    //        txtVendorCompany.Text = dt.Rows[0]["CompanyComboID"].ToString();
    //    }
    //}
    protected void ddlitemid_SelectedIndexChanged(object sender, EventArgs e)
    {
        binditemVariantid();
    }

    protected void ddlVendorContactID_SelectedIndexChanged1(object sender, EventArgs e)
    {
        string[] str1 = ddlVendorContactID.SelectedValue.Split('~');
        SqlDataAdapter adp = new SqlDataAdapter(" exec GetDeliveryVendorBind @CompanyID='" + str1[1] + "'", con_NovaGold);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            txtVendorCompany.Text = dt.Rows[0]["CompanyComboID"].ToString();
        }
    }

    protected void btn_CreateSingleitem_Click(object sender, EventArgs e)
    {
        ViewState["id"] = null;
        UpdatePanel2.Update();
        // Session["AssociateRecordID"] = null;
        Response.Redirect("CreateSingleitem.aspx");

    }

}