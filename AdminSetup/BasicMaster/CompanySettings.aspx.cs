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
                bindTransactionEntityTypeID();
                bindCompany();
             
                bindCity();
                bindCountry();
            }
        }
        else
        {
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), Guid.NewGuid().ToString("N"), "self.parent.location='../../login.aspx';", true);
        }
    }
    public void bindCity()
    {

        SqlDataAdapter sda = new SqlDataAdapter(@"exec showcity", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlcityid.DataSource = dt;
            ddlcityid.DataTextField = "district_name";
            ddlcityid.DataValueField = "district_id";
            ddlcityid.DataBind();

        }
        else
        {
            ddlcityid.DataSource = null;
            ddlcityid.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }
    public void bindCountry()
    {

        SqlDataAdapter sda = new SqlDataAdapter(@"exec bind_Country", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
           ddlcountry.DataSource = dt;
            ddlcountry.DataTextField = "name";
            ddlcountry.DataValueField = "country_id";
            ddlcountry.DataBind();

        }
        else
        {
            ddlcountry.DataSource = null;
            ddlcountry.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }
    public void bindTransactionEntityTypeID()
    {

        SqlDataAdapter sda = new SqlDataAdapter(@"exec BindTransactionEntityType", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
           ddltransactionentity.DataSource = dt;
            ddltransactionentity.DataTextField = "TransactionEntityType";
            ddltransactionentity.DataValueField = "TransactionEntityTypeID";
            ddltransactionentity.DataBind();

        }
        else
        {
            ddltransactionentity.DataSource = null;
            ddltransactionentity.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }
    public void bindCompany()
    {

        SqlDataAdapter sda = new SqlDataAdapter(@"exec bindCompany", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
           ddlcompanyid.DataSource = dt;
            ddlcompanyid.DataTextField = "name";
            ddlcompanyid.DataValueField = "firm_id";
            ddlcompanyid.DataBind();

        }
        else
        {
            ddlcompanyid.DataSource = null;
            ddlcompanyid.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }
    public void bindaddress()
    {

        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.bindcompanyAddresses_companyID'" + ddlcompanyid.SelectedValue + "'", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
         ddladdressid.DataSource = dt;
            ddladdressid.DataTextField = "Address";
            ddladdressid.DataValueField = "CompanyAddressId";
            ddladdressid.DataBind();

        }
        else
        {
            ddladdressid.DataSource = null;
            ddladdressid.DataBind();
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
        System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock('Company Settings', 'Button2');", true);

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
            //Label lblitemvariantid = (Label)(gvwRecord.Rows[i].FindControl("lblitemvariantid"));
            //Label lblitemclassdeliverydesign = (Label)(gvwRecord.Rows[i].FindControl("lblitemclassdeliverydesign"));
            //Label lblcurrency = (Label)(gvwRecord.Rows[i].FindControl("lblcurrency"));
            //Label lblcharges = (Label)(gvwRecord.Rows[i].FindControl("lblcharges"));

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
            System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock('Company Settings', 'Button2');", true);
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
        SqlDataAdapter adp = new SqlDataAdapter(" exec NovaGold.dbo.GetCompanysettings'" + lbl_srno.ToString() + "'",con_NovaGold);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
           txtcontactid.Text = dt.Rows[0]["ContactID"].ToString();
            txtshortname.Text = dt.Rows[0]["ShortDisplayName"].ToString();
      ddlactive.SelectedValue= dt.Rows[0]["Active"].ToString();
            ddladdressid.SelectedValue = dt.Rows[0]["AddressID"].ToString();
           ddlcompanyid.SelectedValue = dt.Rows[0]["CompanyID"].ToString();
            ddlcityid.SelectedValue = dt.Rows[0]["CityID"].ToString();
          ddlcountry.SelectedValue = dt.Rows[0]["CountryID"].ToString();
          ddltransactionentity.Text= dt.Rows[0]["CompanyTransactionTypeEntityID"].ToString();
            //  ddlwarehouseid.SelectedValue = dt.Rows[0]["WarehouseID"].ToString();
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
            SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.showCompanySettings", con_NovaGold);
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
            string[] Id = txtcontactid.Text.Split(':');
            SqlCommand cmd = new SqlCommand("exec InsertCompanySettings @CityID='" + ddlcityid.SelectedValue + "',@CountryID='"+ddlcountry.SelectedValue+ "',@CompanyTransactionTypeEntityID='"+ddltransactionentity.SelectedValue+ "',  @ContactID='" + Id[3].Trim() + "', @CompanyID='" + ddlcompanyid.SelectedValue + "',@AddressID='" + ddladdressid.SelectedValue + "',@Active='" + ddlactive.SelectedValue + "',@ShortDisplayName='" + txtshortname.Text + "'", con_NovaGold);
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
            string[] Id = txtcontactid.Text.Split(':');
            SqlCommand cmd = new SqlCommand("exec UpdateCompanySettings @CompanyComboID='" + ViewState["id"] + "',@CityID='" + ddlcityid.SelectedValue + "',@CountryID='" + ddlcountry.SelectedValue + "',@CompanyTransactionTypeEntityID='"+ddltransactionentity.SelectedValue+ "',  @ContactID='" + Id[3].Trim() + "', @CompanyID='" + ddlcompanyid.SelectedValue + "',@AddressID='" + ddladdressid.SelectedValue + "',@Active='" + ddlactive.SelectedValue + "',@ShortDisplayName='" + txtshortname.Text + "'", con_NovaGold);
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
            SqlCommand cmd = new SqlCommand("delete from NovaGold.dbo.CompanySettings  where CompanyComboID='" + id + "' ", con_NovaGold);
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


        }

    }
    public void clear()
    {

       
        ddlcityid.ClearSelection();
     ddlactive.ClearSelection();
    ddladdressid.ClearSelection();
        ddlcompanyid.ClearSelection();
        ddltransactionentity.ClearSelection();
        txtshortname.Text = "";
        txtcontactid.Text = "";
        ddlcountry.ClearSelection();
    }




    protected void ddlcompanyid_SelectedIndexChanged(object sender, EventArgs e)
    {
        bindaddress();
    }
}
