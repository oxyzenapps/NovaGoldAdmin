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
                Bindbind_Country();
                bindBindItemVariantID();
                bindBindVendorID();

                bindvendorlabourChargesGroup();
                bindcustomerlabourChargesGroup();
            }
        }
        else
        {
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), Guid.NewGuid().ToString("N"), "self.parent.location='../../login.aspx';", true);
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
    void header1_addnew(object sender, EventArgs e)
    {

        clear();
        ViewState["id"] = null;
        //HiddenField1.Value = null;
        UpdatePanel2.Update();
        btn_save.Text = "Save";
        bindgrid();
        System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock('Old Item Labour Charges Group', 'Button2');", true);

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
            System.Web.UI.ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popupScript", "openDialogAndBlock('Old Item Labour Charges Group', 'Button2');", true);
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
        SqlDataAdapter adp = new SqlDataAdapter(" exec NovaGold.dbo.OldItemLabourChargesGroupProcedure @OldItemLabourChargesGroupID='" + lbl_srno.ToString() + "',@flag='GET'", con_NovaGold);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlcountry.SelectedValue = dt.Rows[0]["CountryID"].ToString();
            bindshowcityCountry();
            ddlcity.SelectedValue = dt.Rows[0]["CityID"].ToString();
            showcityLocality();
            ddlLocality.SelectedValue =dt.Rows[0]["LocalityID"].ToString();
            ddlitemvarient.SelectedValue = dt.Rows[0]["ItemVariantID"].ToString();
            ddlvendor.SelectedValue = dt.Rows[0]["VendorID"].ToString();
            bindCompanyComboID();
            ddlvendorcompanycombo.SelectedValue = dt.Rows[0]["VendorCompanyComboID"].ToString();
            ddlVLCGroup.SelectedValue = dt.Rows[0]["VendorLabourChargesGroupID"].ToString();
            ddlCLCGroup.SelectedValue = dt.Rows[0]["CustomerLabourChargesGroupID"].ToString();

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
            SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.OldItemLabourChargesGroupProcedure @flag='SHOW'", con_NovaGold);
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

            string str = "exec NovaGold.dbo.[OldItemLabourChargesGroupProcedure]  @CountryID='" + ddlcountry.SelectedValue + "',@CityID='" + ddlcity.SelectedValue + "',@LocalityID='"+ddlLocality.SelectedValue+"',@ItemVariantID='" + ddlitemvarient.SelectedValue + "',@VendorID='" + ddlvendor.SelectedValue + "',@VendorCompanyComboID='" + ddlvendorcompanycombo.SelectedValue + "',@VendorLabourChargesGroupID='" + ddlVLCGroup.SelectedValue + "',@CustomerLabourChargesGroupID='"+ddlCLCGroup.SelectedValue+"',@flag='INSERT'";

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
            string str = "exec NovaGold.dbo.[OldItemLabourChargesGroupProcedure]  @OldItemLabourChargesGroupID='"+ ViewState["id"] + "',@CountryID='" + ddlcountry.SelectedValue + "',@CityID='" + ddlcity.SelectedValue + "',@LocalityID='"+ddlLocality.SelectedValue+"',@ItemVariantID='" + ddlitemvarient.SelectedValue + "',@VendorID='" + ddlvendor.SelectedValue + "',@VendorCompanyComboID='" + ddlvendorcompanycombo.SelectedValue + "',@VendorLabourChargesGroupID='" + ddlVLCGroup.SelectedValue + "',@CustomerLabourChargesGroupID='"+ddlCLCGroup.SelectedValue+"',@flag='UPDATE'";
            SqlCommand cmd = new SqlCommand(str, con_NovaGold);

            int x = cmd.ExecuteNonQuery();
            if (x > 0)
            {
                MessageBox("Update successfully");
            }
            else
            {
                MessageBox("Cannot update same Information");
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
            SqlCommand cmd = new SqlCommand("exec NovaGold.dbo.OldItemLabourChargesGroupProcedure @OldItemLabourChargesGroupID='" + id + "',@flag='DELETE' ", con_NovaGold);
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
        ddlcountry.ClearSelection();
        ddlcity.ClearSelection();
        ddlLocality.ClearSelection();
        ddlitemvarient.ClearSelection();
        ddlvendor.ClearSelection();
        ddlvendorcompanycombo.ClearSelection();
        ddlVLCGroup.ClearSelection();
        ddlCLCGroup.ClearSelection();
    }
    public void Bindbind_Country()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.[bind_Country]", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlcountry.DataSource = dt;
            ddlcountry.DataTextField = "name";
            ddlcountry.DataValueField = "country_id";
            ddlcountry.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }
    public void bindshowcityCountry()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.showcityCountry @country_id='"+ ddlcountry.SelectedValue + "'", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlcity.DataSource = dt;
            ddlcity.DataTextField = "district_name";
            ddlcity.DataValueField = "district_id";
            ddlcity.DataBind();

        }
           }
    public void showcityLocality()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.showcityLocality   @district_id='" + ddlcity.SelectedValue + "'", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlLocality.DataSource = dt;
            ddlLocality.DataTextField = "locality_name";
            ddlLocality.DataValueField = "locality_id";
            ddlLocality.DataBind();

        }
        else
        {
            ddlcity.DataSource = null;
            ddlcity.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }

    public void bindBindItemVariantID()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindItemVariantID", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlitemvarient.DataSource = dt;
            ddlitemvarient.DataTextField = "ItemVariantDescription";
            ddlitemvarient.DataValueField = "ItemVariantID";
            ddlitemvarient.DataBind();

        }
        else
        {
            ddlitemvarient.DataSource = null;
            ddlitemvarient.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }
    public void bindBindVendorID()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindVendorID", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlvendor.DataSource = dt;
            ddlvendor.DataTextField = "VendorName";
            ddlvendor.DataValueField = "VendorID";
            ddlvendor.DataBind();

        }
        else
        {
            ddlvendor.DataSource = null;
            ddlvendor.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }
    public void bindCompanyComboID()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindVendorContactCompanyComboID @ContactID='"+ ddlvendor.SelectedValue + "'", con_NovaGold);
        DataTable dt = new DataTable();
        sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlvendorcompanycombo.DataSource = dt;
            ddlvendorcompanycombo.DataTextField = "Company";
            ddlvendorcompanycombo.DataValueField = "CompanyComboID";
            ddlvendorcompanycombo.DataBind();

        }
        else
        {
            ddlvendorcompanycombo.DataSource = null;
            ddlvendorcompanycombo.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }

    public void bindvendorlabourChargesGroup()
    {
        SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindLabourChargesGroup", con_NovaGold);
    DataTable dt = new DataTable();
    sda.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ddlVLCGroup.DataSource = dt;
            ddlVLCGroup.DataTextField = "LaborChargesGroupDescription";
            ddlVLCGroup.DataValueField = "LaborChargesGroupID";
            ddlVLCGroup.DataBind();

        }
        else
        {
            ddlVLCGroup.DataSource = null;
            ddlVLCGroup.DataBind();
        }
        dt.Clear();
        sda.Dispose();
    }

    public void bindcustomerlabourChargesGroup()
{
    SqlDataAdapter sda = new SqlDataAdapter(@"exec NovaGold.dbo.BindLabourChargesGroup", con_NovaGold);
    DataTable dt = new DataTable();
    sda.Fill(dt);
    if (dt.Rows.Count > 0)
    {
        ddlCLCGroup.DataSource = dt;
        ddlCLCGroup.DataTextField = "LaborChargesGroupDescription";
        ddlCLCGroup.DataValueField = "LaborChargesGroupID";
            ddlCLCGroup.DataBind();

    }
    else
    {
        ddlCLCGroup.DataSource = null;
            ddlCLCGroup.DataBind();
    }
    dt.Clear();
    sda.Dispose();
}

protected void ddlcountry_SelectedIndexChanged(object sender, EventArgs e)
    {
        bindshowcityCountry();
    }

    protected void ddlvendor_SelectedIndexChanged(object sender, EventArgs e)
    {
        bindCompanyComboID();
    }



    protected void ddlcity_SelectedIndexChanged(object sender, EventArgs e)
    {
        showcityLocality();

    }


}
