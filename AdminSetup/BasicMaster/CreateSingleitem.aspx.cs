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

                bindItemID();
                bindDeliveryDesignClass();
                //bindUnitID();
                // BindVendorCompany();
                GetDeliveryVendorBind();
                BindTagValueID();
                bindvendorlabourChargesClass();
                bindcustomerlabourChargesClass();
                bindcurrency();
                bindUnitID();
                BindSizeCategory();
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


    public void BindSizeCategory()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindSizeCategory", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlDeliveryDesignSizeCategory.DataSource = dt;
            ddlDeliveryDesignSizeCategory.DataTextField = "SizeCategory";
            ddlDeliveryDesignSizeCategory.DataValueField = "SizeCategoryID";
            ddlDeliveryDesignSizeCategory.DataBind();

        }
      
        dt.Clear();
        sda.Dispose();
    }

    public void bindSizes()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindSizes'" + ddlDeliveryDesignSizeCategory.SelectedValue + "'", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlSizes.DataSource = dt;
            ddlSizes.DataTextField = "Size";
            ddlSizes.DataValueField = "AutoID";
            ddlSizes.DataBind();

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
    //void header1_addnew(object sender, EventArgs e)
    //{

    //    clear();
    //    ViewState["id"] = null;
    //    //HiddenField1.Value = null;
    //    UpdatePanel2.Update();
    //    btn_save.Text = "Save";
    //    bindgrid();
    //    System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock('Delivery Design', 'Button2');", true);

    //}

    void header1_reloadframe(object sender, EventArgs e)
    {

        Response.Redirect(Page.Request.RawUrl);
    }


    //void header1_editrecord(object sender, EventArgs e)
    //{

    //    int count = 0;
    //    for (int i = 0; i < gvwRecord.Rows.Count; i++)
    //    {
    //        CheckBox chkmarks = (CheckBox)(gvwRecord.Rows[i].FindControl("cbselectrow"));

    //        Label lbl_srno = (Label)(gvwRecord.Rows[i].FindControl("lbl_srno"));

    //        if (chkmarks.Checked)
    //        {
    //            count = count + 1;
    //            HiddenField1.Value = lbl_srno.Text;
    //        }

    //    }
    //    if (count == 1)
    //    {
    //        btn_save.Text = "Update";
    //        GetRecord(HiddenField1.Value);
    //        System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock('Delivery Design', 'Button2');", true);
    //    }
    //    else if (count == 0)
    //    {
    //        MessageBox("Please select a row.");
    //    }
    //    else
    //    {
    //        MessageBox("Please select only one row.");
    //    }

    //}

    //public void GetRecord(string lbl_srno)
    //{
    //    SqlDataAdapter adp = new SqlDataAdapter(" exec NovaGold.dbo.GetallDeliveryDesigns'" + lbl_srno.ToString() + "'", con_NovaGold);
    //    DataTable dt = new DataTable();
    //    adp.Fill(dt);
    //    if (dt.Rows.Count > 0)
    //    {
    //        txtdesigndescription.Text = dt.Rows[0]["DeliveryDesignDescription"].ToString();
    //        ddldeliverydesign.SelectedValue = dt.Rows[0]["DeliveryDesignClassID"].ToString();
    //        ddlitemid.SelectedValue = dt.Rows[0]["ItemID"].ToString();
    //        binditemVariantid();
    //        ddlitemvariantid.SelectedValue = dt.Rows[0]["ItemVariantID"].ToString();
    //        //txtquantity.Text = dt.Rows[0]["Quntity"].ToString();
    //        //ddlunitid.SelectedValue = dt.Rows[0]["UnitID"].ToString();

    //        //txtNW.Text = dt.Rows[0]["NW"].ToString();
    //        //txtHeight.Text = dt.Rows[0]["Height"].ToString();
    //        //txtWidth.Text = dt.Rows[0]["Width"].ToString();
    //        //txtHWUnit.Text = dt.Rows[0]["HWUnit"].ToString();
    //        ddlVendorContactID.SelectedValue = dt.Rows[0]["VendorContactID"].ToString();
    //        //BindVendorCompany();
    //        txtVendorCompany.Text = dt.Rows[0]["VendorCompanyComboID"].ToString();
    //        ddlDeliveryDesignInvoiceTypeID.SelectedValue = dt.Rows[0]["DeliveryDesignInvoiceTypeID"].ToString();
    //        ddlDDBType.SelectedValue = dt.Rows[0]["DeliveryDesignBillingTypeID"].ToString();
    //        txtDeliveryDesignSKUID.Text = dt.Rows[0]["DeliveryDesignSKUID"].ToString();

    //        ViewState["id"] = lbl_srno.ToString();






    //    }
    //    UpdatePanel2.Update();
    //}
    //
    //void header1_deleterecord(object sender, EventArgs e)
    //{

    //    int count = 0;
    //    for (int i = 0; i < gvwRecord.Rows.Count; i++)
    //    {
    //        CheckBox chkmarks = (CheckBox)(gvwRecord.Rows[i].FindControl("cbselectrow"));
    //        Label lbl_srno = (Label)gvwRecord.Rows[i].FindControl("lbl_srno");
    //        if (chkmarks.Checked)
    //        {
    //            count = count + 1;
    //            HiddenField1.Value = lbl_srno.Text;
    //            deleterecord(HiddenField1.Value);
    //        }

    //    }
    //    bindgrid();
    //    if (count == 0)
    //    {
    //        MessageBox("Please select a row.");
    //    }
    //}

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


    public void addnewcontact()
    {
        string path1 = "", domain1 = "";
        string path2 = "", domain2 = "";
        try
        {
            if (con_NovaGold.State == ConnectionState.Closed)
            {
                con_NovaGold.Open();
            }
            if (fup_DeliveryDesign1.HasFile)
            {

                domain1 = "/IMG_DeliveryDesign1/" + fup_DeliveryDesign1.FileName;

                AmazonUploader myUploader = new AmazonUploader();
                string Filename = fup_DeliveryDesign1.FileName;
                System.IO.Stream st = fup_DeliveryDesign1.PostedFile.InputStream;
                bool a = myUploader.sendMyFileToS3(st, "gold.novabills.com", "IMG_DeliveryDesign1", Filename);
                if (a == false) { MessageBox("File Upload Error"); }

                //fup_DeliveryDesign1.SaveAs(Server.MapPath(path1));
            }
            if (fup_DeliveryDesign2.HasFile)
            {

                domain2 = "/IMG_DeliveryDesign2/" + fup_DeliveryDesign2.FileName;
                AmazonUploader myUploader = new AmazonUploader();
                string Filename = fup_DeliveryDesign2.FileName;
                System.IO.Stream st = fup_DeliveryDesign2.PostedFile.InputStream;
                bool a = myUploader.sendMyFileToS3(st, "gold.novabills.com", "IMG_DeliveryDesign2", Filename);
                if (a == false) { MessageBox("File Upload Error"); }
                // fup_DeliveryDesign2.SaveAs(Server.MapPath(path2));
            }
            string DeliveryDesignID = "";
            string DeliveryDesignVariantID = "1";
            string[] str1 = ddlVendorContactID.SelectedValue.Split('~');
            //string str = "exec NovaGold.dbo.[Insert_Single_Delivery_Design]   @ItemID = '" + ddlitemid.SelectedValue + "', @ItemVariantID= '" + ddlitemvariantid.SelectedValue + "',@DeliveryDesignClassID= '" + ddldeliverydesign.SelectedValue + "', @DeliveryDesignDescription= '" + (txtdesigndescription.Text).Replace("'", "`") + "',@DeliveryDesignSKUID='" + txtDeliveryDesignSKUID.Text.Trim() + "',@VendorContactID='" + str1[0] + "',@VendorCompanyComboID='" + txtVendorCompany.Text + "',@VariantDescription='" + VariantDescription.Text+ "',@UnitID='" +ddlunitid.SelectedValue + "',@Gw='" +txtquantity.Text +"',@Height='" +txtHeight.Text +"',@width='" +txtWidth.Text +"',@HWunit='" +txtHWUnit.Text +"',@ImageName1='" +txtimgname1.Text +"',@ImageName2='" + txtimgname2.Text+"',@DeliveryDesignImage1='" + domain1 + "',@DeliveryDesignImage2='" + domain2 + "',@TagValueList='" +ddltagvalue.SelectedValue +"',@Currency='" +ddlcurrency.SelectedValue + "',@VendorLabourChargesGroupID='" + ddlvendorlabourchargesclass.SelectedValue + "',@CustomerLabourChargesGroupID='" + ddlcustomerlabourchargesclass.SelectedValue + "',@BatchNo='"+ txtBatchNo.Text+ "',@SerialNo='"+txtSerialNo.Text+"'";
            //SqlCommand cmd = new SqlCommand(str, con_NovaGold);
            //int x = cmd.ExecuteNonQuery();
            string tagValueList = TagValuedataID.Text;
                SqlDataAdapter adap5 = new SqlDataAdapter("exec NovaGold.dbo.[Insert_Single_Delivery_Design]   @ItemID = '" + ddlitemid.SelectedValue + "', @ItemVariantID= '" + ddlitemvariantid.SelectedValue + "',@DeliveryDesignClassID= '" + ddldeliverydesign.SelectedValue + "', @DeliveryDesignDescription= '" + (txtdesigndescription.Text).Replace("'", "`") + "',@DeliveryDesignSKUID='" + txtDeliveryDesignSKUID.Text.Trim() + "',@VendorContactID='" + str1[0] + "',@VendorCompanyComboID='" + txtVendorCompany.Text + "',@VariantDescription='" + VariantDescription.Text + "',@UnitID='" + ddlunitid.SelectedValue + "',@Gw='" + txtquantity.Text + "',@Height='" + txtHeight.Text + "',@width='" + txtWidth.Text + "',@HWunit='" + txtHWUnit.Text + "',@ImageName1='" + txtimgname1.Text + "',@ImageName2='" + txtimgname2.Text + "',@DeliveryDesignImage1='" + domain1 + "',@DeliveryDesignImage2='" + domain2 + "',@TagValueList='" + tagValueList + "',@Currency='" + ddlcurrency.SelectedValue + "',@VendorLabourChargesGroupID='" + ddlvendorlabourchargesclass.SelectedValue + "',@CustomerLabourChargesGroupID='" + ddlcustomerlabourchargesclass.SelectedValue + "',@BatchNo='" + txtBatchNo.Text + "',@SerialNo='" + txtSerialNo.Text + "'", con_NovaGold);
                DataSet ds5 = new DataSet();
                adap5.Fill(ds5);
            int count = ds5.Tables.Count;
            count = count - 1;
            if (ds5.Tables[count].Rows.Count > 0)
                {
                    DeliveryDesignID = ds5.Tables[count].Rows[0][0].ToString();
                }
            int x = Convert.ToInt32(DeliveryDesignID);
            string str3 = "";
            int x3 = 0;
            if (x >0)
            {
                SqlDataAdapter adap6 = new SqlDataAdapter("exec NovaGold.dbo.insertVendorownedWarehouseStockHeader @VendorWarehouseInwardID='0',@VendorContactID='" + str1[0] + "',@VendorcompanyComboID='" + txtVendorCompany.Text + "',@InwardContactID='" + txtInwardContactID.Text + "',@VendorInwardReferenceNo='" + txtVendorInwardReferenceNo.Text + "',@Description='" + txtDescription.Text + "',@VendorOrderID='0'", con_NovaGold);
                DataTable ds6 = new DataTable();
                adap6.Fill(ds6);
                if(ds6.Rows.Count>0)
                {
                    x3 = int.Parse(ds6.Rows[0][0].ToString());
                }
               
            }
                if (x3 > 0)
                {
                if (x>0)
                {
                    string type = "insert";
                    int VendorWarehouseInwardID = x3;
                    string VendorContactID = str1[0];
                    int InwardLineID = 0;
                    string Size = ddlSizes.SelectedValue;
                    string BatchNo = txtBatchNo.Text;
                    string SerialNo = txtSerialNo.Text;
                    string GW = txtquantity.Text;
                    int NW = 0;
                    string UnitID = ddlunitid.SelectedValue;
                    string VendorcompanyComboID = txtVendorCompany.Text;

                    insertupdateDeliveryDesignVariantStock("insert", x3, str1[0], "0", DeliveryDesignID, DeliveryDesignVariantID, ddlSizes.SelectedValue, txtBatchNo.Text, txtSerialNo.Text, txtquantity.Text, "0", ddlunitid.SelectedValue, txtVendorCompany.Text);
                }

                    MessageBox("Insert successfully");



                }
                else
                {
                    MessageBox("Cannot Insert same Information  ");
                }

                //   cmd.Dispose();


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

    public void insertupdateDeliveryDesignVariantStock(string @type, int @VendorWarehouseInwardID, string @VendorContactID, string @InwardLineID, string @DeliveryDesignID, string @DeliveryDesignVariantID, string @Size, string @BatchNo, string @SerialNo, string @GW, string @NW, string @UnitID, string @VendorcompanyComboID)
    {

        string s = "";
        string result = "";
        try
        {
            if (con_NovaGold.State == ConnectionState.Closed)
            {
                con_NovaGold.Open();
            }
            SqlCommand cmd = new SqlCommand("exec NovaGold.dbo.insertupdateDeliveryDesignVariantStock 'insert', '" + @VendorWarehouseInwardID + "','" + @VendorContactID + "','" + @InwardLineID + "', '" + @DeliveryDesignID + "','" + @DeliveryDesignVariantID + "','" + @Size + "','" + @BatchNo + "','" + @SerialNo + "','" + @GW + "','','" + @UnitID + "','','','" + @VendorcompanyComboID + "'", con_NovaGold);

            int i = cmd.ExecuteNonQuery();
            if (i > 0)
            {

                SqlDataAdapter cmd1 = new SqlDataAdapter("exec NovaGold.dbo.[get_StockUploadDetails]  @DeliveryDesignID='" + DeliveryDesignID + "',@DeliveryDesignVariantID='" + DeliveryDesignVariantID + "'", con_NovaGold);
                DataTable dt1 = new DataTable();
                cmd1.Fill(dt1);
                if (dt1.Rows.Count > 0)
                {

                    for (int i2 = 0; i2 < dt1.Rows.Count; i2++)
                    {
                        if (dt1.Rows.Count > 0)
                        {
                            SqlDataAdapter cmd2 = new SqlDataAdapter("exec NovaGold.dbo.insertDeliveryDesignVariantStockMaterialDetails 'insert','" + VendorWarehouseInwardID + "', '0','0', '" + dt1.Rows[i2]["ItemID"].ToString() + "','" + dt1.Rows[i2]["ItemVariantID"].ToString() + "','1','',''", con_NovaGold);
                        }
                    }


                }

                result = "Save  Delivery DesignVariant Stock";
            }
            else
            {
                result = "Some Thing Wrong";
            }
            if (con_NovaGold.State == ConnectionState.Open)
            {
                con_NovaGold.Close();
            }
        }
        catch (Exception ex)
        {
            s = "false";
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
          
        }
        catch
        {
        }
    }

    //fun to edit value





    public void clear()
    {

        txtdesigndescription.Text = "";
        ddldeliverydesign.ClearSelection();
        txtimgname1.Text = "";
        txtimgname2.Text = "";
        ddlitemvariantid.ClearSelection();
        ddlitemid.ClearSelection();
        ddlunitid.ClearSelection();
        txtquantity.Text = "";
        //txtNW.Text = "";
        txtHeight.Text = "";
        txtWidth.Text = "";
        txtHWUnit.Text= "";
        ddlVendorContactID.ClearSelection();
        txtVendorCompany.Text = "";
        txtDeliveryDesignSKUID.Text = "";
        VariantDescription.Text = "";
        ddlvendorlabourchargesclass.ClearSelection();
        ddlcustomerlabourchargesclass.ClearSelection();
        ddlcurrency.ClearSelection();
        ddltagvalue.ClearSelection();
        txtBatchNo.Text = "";
        txtSerialNo.Text = "";
        txtVendorInwardReferenceNo.Text = "";
        txtDescription.Text = "";
        txtInwardContactID.Text = "";
        TagValuedata.Text = "";
        TagValuedataID.Text = "";
        ddlDeliveryDesignSizeCategory.ClearSelection();
        ddlSizes.ClearSelection();
    }




    //public void GetDeliveryDesignBillingType()
    //{
    //    SqlDataAdapter adp = new SqlDataAdapter(" exec dbo.GetDeliveryDesignBillingType", con_NovaGold);
    //    DataTable dt = new DataTable();
    //    adp.Fill(dt);
    //    if (dt.Rows.Count > 0)
    //    {
    //        ddlDDBType.DataSource = dt;
    //        ddlDDBType.DataTextField = "DeliveryDesignBillingTypeDescription";
    //        ddlDDBType.DataValueField = "DeliveryDesignBillingTypeID";
    //        ddlDDBType.DataBind();
    //    }
    //}

    //public void BindDeliveryDesignInvoiceTypeID()
    //{
    //    SqlDataAdapter adp = new SqlDataAdapter(" exec dbo.GetDeliveryDesignBillingType", con_NovaGold);
    //    DataTable dt = new DataTable();
    //    adp.Fill(dt);
    //    if (dt.Rows.Count > 0)
    //    {
    //        ddlDeliveryDesignInvoiceTypeID.DataSource = dt;
    //        ddlDeliveryDesignInvoiceTypeID.DataTextField = "DeliveryDesignBillingTypeDescription";
    //        ddlDeliveryDesignInvoiceTypeID.DataValueField = "DeliveryDesignBillingTypeID";
    //        ddlDeliveryDesignInvoiceTypeID.DataBind();
    //    }
    //}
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

    protected void ResetTag(object sender, EventArgs e)
    {
        TagValuedata.Text = "";
        TagValuedataID.Text = "";
    }

    protected void btn_edit_cnl_Click(object sender, EventArgs e)
    {
        //clear();
        Response.Redirect(Page.Request.RawUrl);

    }
    //----------------------------------------------------------------------------------
    protected void btnback_Click(object sender, EventArgs e)
    {
        Response.Redirect("DeliveryDesigns.aspx");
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

    }
    public void BindTagValueID()
    {
        SqlDataAdapter adp = new SqlDataAdapter(" exec NovaGold.dbo.bindDeliveryDesignTag", con_NovaGold);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddltagvalue.DataSource = dt;
            ddltagvalue.DataTextField = "TagValue";
            ddltagvalue.DataValueField = "TagValueID";
            ddltagvalue.DataBind();
        }
    }

    protected void ddltagvalue_SelectedIndexChanged1(object sender, EventArgs e)
    {
        if (TagValuedata.Text == "")
        {
            TagValuedata.Text = ddltagvalue.SelectedItem.ToString();
            TagValuedataID.Text = ddltagvalue.SelectedValue;
        }
        else
        {
            TagValuedata.Text = TagValuedata.Text + "," + ddltagvalue.SelectedItem.ToString();
            TagValuedataID.Text = TagValuedataID.Text + "," + ddltagvalue.SelectedValue;
        }
    }

    protected void ddlDeliveryDesignSizeCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        bindSizes();
    }
}